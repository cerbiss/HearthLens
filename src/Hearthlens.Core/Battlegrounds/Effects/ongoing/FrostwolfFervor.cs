namespace Hearthlens.Core.Battlegrounds.Effects.Ongoing;

/// <summary>
/// Frostwolf Fervor (BG22_HERO_002p): "When you have space in combat, summon a copy of your highest-Attack minion."
/// </summary>
[CardEffect("BG22_HERO_002p")]
internal sealed class FrostwolfFervor : CombatEffect
{
    public override void OnFightStart(Fight fight, Unit self) => TrySummon(fight, self);

    public override void AfterFriendlyDeath(Fight fight, Unit self, Unit dead) => TrySummon(fight, self);

    private static void TrySummon(Fight fight, Unit self)
    {
        while (!self.Side.IsFull)
        {
            var source = fight.Best(fight.Alive(self.Side), u => u.Attack);
            if (source is null)
            {
                return;
            }

            fight.Summon(self.Side, source.ToSimMinion(), self.Side.Count);
        }
    }
}
