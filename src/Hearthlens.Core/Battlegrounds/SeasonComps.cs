using System.Reflection;
using System.Text.Json;

namespace Hearthlens.Core.Battlegrounds;

/// <summary>
/// Comp guides for the current Battlegrounds season, shipped with the app (Data/season-comps.json, one entry per
/// comp, from the guides on HSReplay.net). They fill in comps the stats pool has no numbers for yet: the advisor
/// then shows the guide's cards, tips and when to commit, with a neutral placement instead of a measured one.
/// Comps that have measured stats always win over a guide with the same id.
/// </summary>
internal static class SeasonComps
{
    /// <summary>
    /// Placement used for a guide without measured stats: close to the middle of the measured comps, so a guide
    /// is neither favored nor punished by the ranking until real numbers arrive.
    /// </summary>
    internal const double GuidePlacement = 3.6;

    internal const string ResourceName = "Hearthlens.Core.season-comps.json";

    private static readonly Lazy<IReadOnlyList<MetaComp>> Cached = new(() => Parse(ReadResource()));

    /// <summary>The bundled guides, parsed once. Never throws: a broken resource yields no guides.</summary>
    public static IReadOnlyList<MetaComp> All => Cached.Value;

    /// <summary>
    /// The guide the final board is playing, or null. It needs at least two of the guide's core cards, one of them
    /// core to no other guide: shared engines (Drakkari Enchanter with Efficient Engineer) do not say which comp it
    /// is. Ties go to the comp with more matching cards. Pass normal (not golden) card ids. Recorded with each shared
    /// game so the stats pool can measure the comp.
    /// </summary>
    public static string? MatchArchetype(IEnumerable<string> boardCards)
    {
        var board = new HashSet<string>(boardCards, StringComparer.Ordinal);
        var coreUses = All.SelectMany(c => c.Cards.Where(x => x.Status == "CORE"))
            .GroupBy(x => x.CardId, StringComparer.Ordinal)
            .ToDictionary(g => g.Key, g => g.Count(), StringComparer.Ordinal);
        string? best = null;
        var bestCore = 0;
        var bestTotal = 0;
        foreach (var comp in All)
        {
            var core = comp.Cards.Where(c => c.Status == "CORE" && board.Contains(c.CardId)).ToList();
            if (core.Count < 2 || !core.Any(c => coreUses[c.CardId] == 1))
            {
                continue;
            }

            var total = comp.Cards.Count(c => board.Contains(c.CardId));
            if (core.Count > bestCore || (core.Count == bestCore && total > bestTotal))
            {
                best = comp.Id;
                bestCore = core.Count;
                bestTotal = total;
            }
        }

        return best;
    }

    internal static IReadOnlyList<MetaComp> Parse(string? json)
    {
        var result = new List<MetaComp>();
        if (string.IsNullOrWhiteSpace(json))
        {
            return result;
        }

        try
        {
            using var doc = JsonDocument.Parse(json);
            if (!doc.RootElement.TryGetProperty("comps", out var comps) || comps.ValueKind != JsonValueKind.Array)
            {
                return result;
            }

            foreach (var comp in comps.EnumerateArray())
            {
                if (TryParseComp(comp, out var meta))
                {
                    result.Add(meta);
                }
            }
        }
        catch (JsonException ex)
        {
            Diag.Error("Season comp guides unreadable", ex);
        }

        return result;
    }

    private static bool TryParseComp(JsonElement comp, out MetaComp meta)
    {
        meta = null!;
        var id = Text(comp, "compId");
        if (id.Length == 0)
        {
            return false;
        }

        var cards = new List<MetaCompCard>();
        if (comp.TryGetProperty("cards", out var list) && list.ValueKind == JsonValueKind.Array)
        {
            foreach (var card in list.EnumerateArray())
            {
                var cardId = Text(card, "cardId");
                if (cardId.Length > 0)
                {
                    cards.Add(new MetaCompCard(cardId, Text(card, "status") is { Length: > 0 } status ? status : "ADDON"));
                }
            }
        }

        var tribes = new List<string>();
        var tribe = Text(comp, "tribe");
        if (tribe.Length > 0)
        {
            tribes.Add(tribe);
        }

        meta = new MetaComp(
            id,
            Text(comp, "name") is { Length: > 0 } name ? name : BattlegroundsMeta.Prettify(id),
            Text(comp, "powerLevel"),
            Text(comp, "difficulty"),
            tribes,
            cards,
            Text(comp, "whenToCommit") is { Length: > 0 } when ? when : null,
            Text(comp, "tip") is { Length: > 0 } tip ? tip : null,
            GuidePlacement,
            new Dictionary<int, double>(),
            new Dictionary<string, (int DataPoints, double Placement)>(StringComparer.Ordinal))
        {
            Source = "guide",
        };
        return true;
    }

    private static string Text(JsonElement e, string name) =>
        e.ValueKind == JsonValueKind.Object && e.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String
            ? v.GetString() ?? string.Empty
            : string.Empty;

    private static string? ReadResource()
    {
        using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(ResourceName);
        if (stream is null)
        {
            Diag.Error("Season comp guides missing from the build", new InvalidOperationException(ResourceName));
            return null;
        }

        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }
}
