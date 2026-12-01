namespace Hearthlens.Core.Battlegrounds.Effects.Ongoing;

/// <summary>
/// Stormpike Strength (BG22_HERO_003p): "When you have space in combat, summon a copy of your highest-Health minion."
/// </summary>
[CardEffect("BG22_HERO_003p")]
internal sealed class StormpikeStrength : CombatEffect
{
    public override void OnFightStart(Fight fight, Unit self) => TrySummon(fight, self);

    public override void AfterFriendlyDeath(Fight fight, Unit self, Unit dead) => TrySummon(fight, self);

    private static void TrySummon(Fight fight, Unit self)
    {
        while (!self.Side.IsFull)
        {
            var source = fight.Best(fight.Alive(self.Side), u => u.Health);
            if (source is null)
            {
                return;
            }

            fight.Summon(self.Side, source.ToSimMinion(), self.Side.Count);
        }
    }
}
