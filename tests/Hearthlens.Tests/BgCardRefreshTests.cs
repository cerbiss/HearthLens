using System.Collections.Concurrent;
using System.Net;
using System.Text;
using System.Text.Json;
using Hearthlens.Core.Cards;
using Xunit;

namespace Hearthlens.Tests;

/// <summary>The card list arrives in pages; they are fetched together and must be saved whole and in order.</summary>
public sealed class BgCardRefreshTests
{
    private sealed class Pages(int total, int? failAt = null) : HttpMessageHandler
    {
        public ConcurrentBag<int> Offsets { get; } = [];

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var offset = int.Parse(request.RequestUri!.Query.Split("offset=")[1].Split('&')[0]);
            Offsets.Add(offset);
            // Later pages answer first, so the order of arrival differs from the order of the list.
            await Task.Delay(Math.Max(1, 40 - (offset / 10)), cancellationToken);
            if (offset == failAt)
            {
                return new HttpResponseMessage(HttpStatusCode.InternalServerError);
            }

            var items = Enumerable.Range(offset, Math.Max(0, Math.Min(100, total - offset))).Select(i => $"{{\"id\":{i}}}");
            var json = $"{{\"data\":[{string.Join(',', items)}],\"pagination\":{{\"total\":{total}}}}}";
            return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(json, Encoding.UTF8, "application/json") };
        }
    }

    private static List<int> Saved(string path)
    {
        using var doc = JsonDocument.Parse(File.ReadAllText(path));
        return doc.RootElement.EnumerateArray().Select(e => e.GetProperty("id").GetInt32()).ToList();
    }

    [Fact]
    public async Task All_pages_are_saved_in_list_order()
    {
        var path = Path.Combine(Path.GetTempPath(), $"bgcards-{Guid.NewGuid():N}.json");
        var handler = new Pages(total: 750);
        try
        {
            await BgCardDb.RefreshAsync(new HttpClient(handler), path, CancellationToken.None);

            Assert.Equal(Enumerable.Range(0, 750), Saved(path));
            Assert.Equal(8, handler.Offsets.Count);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public async Task A_missing_page_keeps_the_previous_copy()
    {
        var path = Path.Combine(Path.GetTempPath(), $"bgcards-{Guid.NewGuid():N}.json");
        File.WriteAllText(path, "[{\"id\":-1}]");
        try
        {
            await BgCardDb.RefreshAsync(new HttpClient(new Pages(total: 750, failAt: 300)), path, CancellationToken.None);

            Assert.Equal([-1], Saved(path));
        }
        finally
        {
            File.Delete(path);
        }
    }
}
