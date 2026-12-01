namespace Hearthlens.Core.Battlegrounds.Effects.Deaths;

/// <summary>
/// Timewarped Spirit of Air (BG34_Giant_592): "Deathrattle: Give a random friendly minion Windfury, Divine Shield, and
/// Taunt." Golden: 2 random friendly minions.
/// </summary>
[CardEffect("BG34_Giant_592")]
internal sealed class TimewarpedSpiritOfAir : CombatEffect
{
    private const Keyword Keywords = Keyword.Windfury | Keyword.DivineShield | Keyword.Taunt;

    public override void Deathrattle(Fight fight, Unit self)
    {
        foreach (var unit in fight.RandomDistinct(fight.Alive(self.Side), self.Pick(1, 2)))
        {
            fight.GiveKeywords(unit, Keywords);
        }
    }
}
