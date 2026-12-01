namespace Hearthlens.Core.Battlegrounds.Effects.Deaths;

/// <summary>
/// Timewarped Festergut (BG34_Giant_590): "Deathrattle: Summon and get a random Undead Creation." Golden: 2.
/// In combat this summons a Putricide's Creation (1/1) as a best-effort approximation.
/// </summary>
[CardEffect("BG34_Giant_590")]
internal sealed class TimewarpedFestergut : CombatEffect
{
    public override void Deathrattle(Fight fight, Unit self)
    {
        var creation = SimMinion.Create("BG25_HERO_100pt", 1, 1);
        fight.SummonAt(self, creation, self.Pick(1, 2));
    }
}
