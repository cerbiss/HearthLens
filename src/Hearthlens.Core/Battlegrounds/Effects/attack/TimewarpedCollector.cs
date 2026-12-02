namespace Hearthlens.Core.Battlegrounds.Effects.Attack;

/// <summary>
/// Timewarped Collector (BG34_Giant_680): "Also damages adjacent minions. Rally: If you control 4 Golden minions, gain
/// Divine Shield."
/// </summary>
[CardEffect("BG34_Giant_680")]
internal sealed class TimewarpedCollector : CombatEffect
{
    public override void OnAttackDamage(Fight fight, Unit self, Unit target)
    {
        var (left, right) = fight.Neighbours(target);
        if (left is not null)
        {
            fight.DealDamage(self, left, self.Attack);
        }

        if (right is not null)
        {
            fight.DealDamage(self, right, self.Attack);
        }
    }

    public override void OnAttack(Fight fight, Unit self, Unit target)
    {
        var golden = 0;
        foreach (var unit in self.Side.Minions)
        {
            if (unit.IsAlive && unit.Golden && ++golden >= 4)
            {
                fight.GiveKeywords(self, Keyword.DivineShield);
                return;
            }
        }
    }
}
