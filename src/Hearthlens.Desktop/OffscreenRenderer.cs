using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Hearthlens.Core;
using Hearthlens.Core.Memory;
using Hearthlens.Core.Tracking;
using Hearthlens.UI;
using Hearthlens.UI.Infrastructure;
using Hearthlens.UI.Main;
using Hearthlens.UI.Overlay;

namespace Hearthlens.Desktop;

/// <summary>
/// <c>--render-ui &lt;folder&gt;</c>: renders the dashboard pages and the overlay to PNGs with a headless renderer,
/// using the player's own history and their latest kept Battlegrounds log. Nothing is shown on screen.
/// With HEARTHLENS_RENDER_SITE=1 it makes the website's screenshots: English, 2x, default panel layout, and each
/// overlay panel also on its own with a transparent background.
/// </summary>
internal static class OffscreenRenderer
{
    private static readonly bool ForSite = Environment.GetEnvironmentVariable("HEARTHLENS_RENDER_SITE") == "1";
    private static readonly double Scale = ForSite ? 2 : 1;

    public static int Run(string folder)
    {
        AppBuilder.Configure<HearthlensApp>()
            .UseSkia()
            .UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false })
            .WithInterFont()
            .SetupWithoutStarting();

        var exitCode = 0;
        using var done = new CancellationTokenSource();
        Dispatcher.UIThread.Post(async () =>
        {
            try
            {
                await RenderAsync(folder);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine(ex);
                exitCode = 1;
            }
            finally
            {
                done.Cancel();
            }
        });
        Dispatcher.UIThread.MainLoop(done.Token);
        return exitCode;
    }

    private static async Task RenderAsync(string folder)
    {
        Directory.CreateDirectory(folder);
        var settings = AppSettings.Load();
        var forcedTheme = Environment.GetEnvironmentVariable("HEARTHLENS_THEME");
        var dark = forcedTheme is { Length: > 0 }
            ? forcedTheme.Equals("dark", StringComparison.OrdinalIgnoreCase)
            : settings.DarkTheme;
        settings.DarkTheme = dark;
        ThemeManager.Apply(dark);
        if (ForSite)
        {
            // In memory only: the renderer never saves settings.
            settings.Locale = "enUS";
            settings.ShowLeaderboardGuides = false;
            settings.Panels.Clear();
            settings.OverlayScale = 1;
            settings.OverlayOpacity = 1;
        }

        var host = new AppHost(settings);
        await host.InitializeAsync(watchLogs: false);
        await host.LoadMetaAsync();
        await host.Main.RefreshAsync();
        host.Main.Busy = string.Empty;
        if (Environment.GetEnvironmentVariable("HEARTHLENS_RENDER_UPDATE") == "1")
        {
            host.Main.SetUpdateReady("0.12.3");
        }

        if (ForSite)
        {
            host.Main.SetMeta(host.Meta);
        }

        var view = new MainView { DataContext = host.Main };
        var main = new Window
        {
            Width = 1260 * Scale,
            Height = 840 * Scale,
            Content = Scale > 1 ? new LayoutTransformControl { LayoutTransform = new ScaleTransform(Scale, Scale), Child = view } : view,
            Background = ThemeBrushes.Get("Bg"),
        };
        main.Show();
        foreach (var page in new[] { "Overview", "Battlegrounds", "Constructed", "History", "Settings" })
        {
            view.ShowPage(page);
            await Save(main, Path.Combine(folder, $"main-{page.ToLowerInvariant()}.png"));
        }

        await SaveCompTiers(view, main, Path.Combine(folder, "main-comps.png"));

        // Phone-sized dashboard: the compact layout used on narrow windows and mobile.
        main.Width = 420 * Scale;
        main.Height = 860 * Scale;
        view.ShowPage("Overview");
        await Save(main, Path.Combine(folder, "main-compact.png"));
        main.Close();

        var overlayView = new OverlayView { DataContext = host.Overlay, Settings = settings };
        var overlay = new Window
        {
            // The overlay scales itself to the window height (1080 units), so a bigger window is a sharper picture.
            Width = 1920 * Scale,
            Height = 1080 * Scale,
            Content = overlayView,
            // Stand-in for the game behind the transparent overlay.
            Background = ForSite ? Brushes.Transparent : new RadialGradientBrush
            {
                GradientStops = { new GradientStop(Color.FromRgb(0x4A, 0x3A, 0x2A), 0), new GradientStop(Color.FromRgb(0x1A, 0x13, 0x0D), 1) },
                RadiusX = new RelativeScalar(0.8, RelativeUnit.Relative),
                RadiusY = new RelativeScalar(0.8, RelativeUnit.Relative),
            },
        };
        overlay.Show();
        overlayView.Fit(1920 * Scale, 1080 * Scale);

        var rating = host.History.RatingHistory().LastOrDefault()?.Rating;
        var moments = new (string Name, Func<BattlegroundsView, bool> When, int Hover)[]
        {
            ("overlay-pick", v => v is { IsHeroSelection: true, HeroOptions.Count: > 1 }, 0),
            ("overlay-trinket", v => v is { IsHeroSelection: false, TrinketOptions.Count: > 1 }, 0),
            ("overlay-discover", v => v is { IsHeroSelection: false, DiscoverOptions.Count: > 1 }, 0),
            ("overlay-game", v => v is { InCombat: false, Turn: >= 6, Shop.Count: >= 3 } && v.Opponents.Count(o => o.LastBoard.Count > 0) >= 3, 3),
        };
        foreach (var (name, when, hover) in moments)
        {
            var battle = await Task.Run(() => host.ReplayLatestBattlegrounds(when));
            if (battle is null)
            {
                Console.WriteLine($"{name}: no kept Battlegrounds log reaches this moment, skipped");
                continue;
            }

            var advisor = new Core.Battlegrounds.BattlegroundsAdvisor { Meta = host.Meta };
            var snapshot = LiveSnapshot.Empty with
            {
                Scene = "GAMEPLAY",
                HearthstoneRunning = true,
                InGame = true,
                GameType = "GT_BATTLEGROUNDS",
                Battlegrounds = advisor.Enrich(battle, rating, host.Cards),
                Rating = rating is { } r ? new BattlegroundsRating(r, 0) : null,
            };
            host.Overlay.Update(snapshot, host.Cards, settings, null, null);
            overlayView.Fit(1920 * Scale, 1080 * Scale);
            overlayView.ShowLeaderboardSlot(hover);
            await Save(overlay, Path.Combine(folder, name + ".png"));
            if (ForSite)
            {
                SavePanels(overlay, overlayView, folder, name);
            }
        }

        host.Overlay.Update(LiveSnapshot.Empty, host.Cards, settings, null, null);
        host.Overlay.LayoutEditing = true;
        await Save(overlay, Path.Combine(folder, "overlay-layout.png"));
        overlay.Close();
    }

    /// <summary>Lets layout settle and card art load, then writes the window's rendered frame.</summary>
    private static async Task Save(Window window, string path)
    {
        var deadline = DateTime.UtcNow.AddSeconds(12);
        do
        {
            await Task.Delay(250);
            Dispatcher.UIThread.RunJobs();
        }
        while (CardArt.InFlight > 0 && DateTime.UtcNow < deadline);

        await Task.Delay(300);
        Dispatcher.UIThread.RunJobs();
        AvaloniaHeadlessPlatform.ForceRenderTimerTick();
        window.CaptureRenderedFrame()?.Save(path, new Avalonia.Media.Imaging.PngBitmapEncoderOptions());
        Console.WriteLine("wrote " + path);
    }

    /// <summary>Every visible overlay panel on its own, cut from the frame, for close-ups.</summary>
    private static void SavePanels(Window window, OverlayView view, string folder, string moment)
    {
        if (window.CaptureRenderedFrame() is not { } frame)
        {
            return;
        }

        foreach (var panel in view.GetVisualDescendants().OfType<MovablePanel>())
        {
            if (!panel.IsEffectivelyVisible || panel.Bounds is not { Width: > 1, Height: > 1 }
                || panel.TransformToVisual(window) is not { } transform)
            {
                continue;
            }

            var area = new Rect(panel.Bounds.Size).TransformToAABB(transform).Intersect(new Rect(window.ClientSize));
            if (area.Width < 2 || area.Height < 2)
            {
                continue;
            }

            using var crop = new Avalonia.Media.Imaging.RenderTargetBitmap(new PixelSize((int)area.Width, (int)area.Height));
            using (var context = crop.CreateDrawingContext())
            {
                context.DrawImage(frame, area, new Rect(area.Size));
            }

            var path = Path.Combine(folder, $"{moment}.{panel.Id}.png");
            crop.Save(path, new Avalonia.Media.Imaging.PngBitmapEncoderOptions());
            Console.WriteLine("wrote " + path);
        }
    }

    /// <summary>The Battlegrounds page scrolled to the comp tier list.</summary>
    private static async Task SaveCompTiers(MainView view, Window window, string path)
    {
        view.ShowPage("Battlegrounds");
        if (view.FindControl<RadioButton>("TabComps") is { } tab && view.FindControl<ScrollViewer>("PageBattlegrounds") is { Content: Visual content } page)
        {
            tab.IsChecked = true;
            await Task.Delay(300);
            Dispatcher.UIThread.RunJobs();
            if (tab.TranslatePoint(default, content) is { } at)
            {
                page.Offset = new Vector(0, Math.Max(0, at.Y - 56));
            }
        }

        await Save(window, path);
    }
}
