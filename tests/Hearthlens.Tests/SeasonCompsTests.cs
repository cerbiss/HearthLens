using System.Text.Json;
using Hearthlens.Core.Battlegrounds;
using Hearthlens.Core.Pool;
using Hearthlens.Core.Tracking;
using Xunit;

namespace Hearthlens.Tests;

/// <summary>The bundled Season 15 comp guides, and how they join the measured comp stats.</summary>
public sealed class SeasonCompsTests
{
    [Fact]
    public void Bundled_guides_load_with_cards_tribe_and_tip()
    {
        var guides = SeasonComps.All;

        Assert.Equal(9, guides.Count);
        var overflow = Assert.Single(guides, c => c.Id == "undead_overflow");
        Assert.Equal("Undead - Overflow", overflow.Name);
        Assert.Equal("S", overflow.PowerLevel);
        Assert.Equal("Easy", overflow.Difficulty);
        Assert.Equal(["UNDEAD"], overflow.Tribes);
        Assert.Contains(overflow.Cards, c => c.CardId == "BG37_871" && c.Status == "CORE");
        Assert.False(string.IsNullOrWhiteSpace(overflow.Tip));
        Assert.False(string.IsNullOrWhiteSpace(overflow.WhenToCommit));
        Assert.All(guides, g => Assert.NotEmpty(g.Cards));
    }

    [Fact]
    public void Guides_without_stats_are_added_with_a_neutral_placement()
    {
        var meta = Offline([Measured("beast_lobster", 3.2)]);

        var merged = meta.WithGuideComps(SeasonComps.All);

        Assert.Equal(1 + SeasonComps.All.Count, merged.Comps.Count);
        var guide = Assert.Single(merged.Comps, c => c.Id == "undead_overflow");
        Assert.Equal(SeasonComps.GuidePlacement, guide.AveragePlacement);
        Assert.Empty(guide.PlacementAtMmr);
    }

    [Fact]
    public void Measured_comps_keep_their_stats_over_a_guide_with_the_same_id()
    {
        var measured = Measured("undead_overflow", 3.1);
        var meta = Offline([measured]);

        var merged = meta.WithGuideComps(SeasonComps.All);

        Assert.Equal(SeasonComps.All.Count, merged.Comps.Count);
        Assert.Equal(3.1, Assert.Single(merged.Comps, c => c.Id == "undead_overflow").AveragePlacement);
    }

    [Fact]
    public void Nothing_is_added_when_every_guide_is_already_measured()
    {
        var meta = Offline(SeasonComps.All.ToList());

        Assert.Same(meta, meta.WithGuideComps(SeasonComps.All));
    }

    [Fact]
    public void Guide_parsing_skips_entries_without_an_id_and_survives_broken_json()
    {
        var parsed = SeasonComps.Parse("""
            { "comps": [
                { "name": "No id" },
                { "compId": "mech_test", "name": "Mech Test", "cards": [ { "cardId": "X1" }, { "status": "CORE" } ] }
            ] }
            """);

        var comp = Assert.Single(parsed);
        Assert.Equal("mech_test", comp.Id);
        Assert.Equal("ADDON", Assert.Single(comp.Cards).Status);

        Assert.Empty(SeasonComps.Parse("not json"));
        Assert.Empty(SeasonComps.Parse(null));
    }

    [Fact]
    public void A_board_matches_the_guide_with_the_most_core_cards()
    {
        // Titus Rivendare and Catacomb Crasher are core to Undead - Overflow (and Titus alone to others: not enough).
        Assert.Equal("undead_overflow", SeasonComps.MatchArchetype(["BG25_354", "BG30_129", "BG35_883"]));
        Assert.Null(SeasonComps.MatchArchetype(["BG25_354"]));
        Assert.Null(SeasonComps.MatchArchetype([]));
    }

    [Fact]
    public void Shared_engine_cards_alone_do_not_name_a_comp()
    {
        // Drakkari Enchanter and Efficient Engineer are core to three guides.
        Assert.Null(SeasonComps.MatchArchetype(["BG26_ICC_901", "BG31_301"]));
        Assert.Equal("dragon_nether_drake", SeasonComps.MatchArchetype(["BG26_ICC_901", "BG31_301", "BG24_003"]));
    }

    [Fact]
    public void Golden_copies_count_through_their_normal_card()
    {
        var board = new[] { "BG25_354_G", "BG30_129_G" }.Select(id => new BgMinion(id, id, 4, 4, true, 5, [])).ToList();
        var details = PoolDetails.From(
            new BgGameDetails(12, 6, 1, null, [], board, [], [], [], []),
            null,
            id => id.Replace("_G", string.Empty));

        Assert.Equal("undead_overflow", details.Archetype);
    }

    [Fact]
    public void Live_placement_replaces_a_guide_only_after_enough_games()
    {
        using var doc = JsonDocument.Parse("""
            { "games": 900, "updated": "2026-12-02T10:00:00.000Z", "heroes": [],
              "archetypes": [
                { "archetype": "undead_overflow", "games": 150, "avgPlacement": 3.1 },
                { "archetype": "beast_goldrinn", "games": 40, "avgPlacement": 2.5 } ] }
            """);
        var pool = PoolClient.Parse(doc.RootElement)!;
        Assert.Equal(150, pool.LiveArchetypes["undead_overflow"].Games);

        var meta = PoolClient.Merge(Offline([Measured("beast_lobster", 3.2)]), pool).WithGuideComps(SeasonComps.All).WithLiveArchetypes();

        var overflow = Assert.Single(meta.Comps, c => c.Id == "undead_overflow");
        Assert.Equal("live", overflow.Source);
        Assert.Equal(3.1, overflow.AveragePlacement);
        var goldrinn = Assert.Single(meta.Comps, c => c.Id == "beast_goldrinn");
        Assert.Equal("guide", goldrinn.Source);
        Assert.Equal(SeasonComps.GuidePlacement, goldrinn.AveragePlacement);
        Assert.Equal(3.2, Assert.Single(meta.Comps, c => c.Id == "beast_lobster").AveragePlacement);
    }

    private static MetaComp Measured(string id, double placement) =>
        new(id, id, "A", "Easy", [], [], null, null, placement, new Dictionary<int, double>(),
            new Dictionary<string, (int DataPoints, double Placement)>(StringComparer.Ordinal));

    private static BattlegroundsMeta Offline(IReadOnlyList<MetaComp> comps) =>
        new(new Dictionary<int, IReadOnlyDictionary<string, MetaHero>>(),
            new List<(int Percentile, int Mmr)>(),
            comps,
            new Dictionary<string, MetaTrinket>(),
            new Dictionary<int, IReadOnlyDictionary<string, MetaCard>>(),
            DateTime.UtcNow);
}
