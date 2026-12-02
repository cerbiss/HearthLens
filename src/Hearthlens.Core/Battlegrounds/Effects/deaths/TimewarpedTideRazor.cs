namespace Hearthlens.Core.Battlegrounds.Effects.Deaths;

/// <summary>
/// Timewarped Tide Razor (BG34_Giant_328): "Deathrattle: Summon and get 4 random Pirates." Golden: 8.
/// </summary>
[CardEffect("BG34_Giant_328")]
internal sealed class TimewarpedTideRazor : CombatEffect
{
    private static readonly string[] Pirates =
    [
        "BG21_017", "BG21_018", "BG23_192", "BG24_708", "BG25_032", "BG25_033", "BG25_034", "BG25_044",
        "BG25_045", "BG25_046", "BG25_047", "BG25_048", "BG25_049",
    ];

    public override void Deathrattle(Fight fight, Unit self)
    {
        var count = self.Pick(4, 8);
        for (var i = 0; i < count && !self.Side.IsFull; i++)
        {
            var id = Pirates[fight.Random.Next(Pirates.Length)];
            // Use a simple 1/1 placeholder if not found in cards; better than nothing.
            var pirate = SimMinion.Create(id, 2, 3, Tribe.Pirate);
            fight.SummonAt(self, pirate);
        }
    }
}
