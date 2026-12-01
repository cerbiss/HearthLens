namespace Hearthlens.Core.Battlegrounds.Effects.Attack;

/// <summary>
/// Timewarped Ultralisk (BG34_Treasure_994): "Also damages adjacent minions. Start of Combat: Double this minion's
/// stats." Golden: Triple. Start of Combat is already resolved at capture; cleave is simulated.
/// </summary>
[CardEffect("BG34_Treasure_994")]
internal sealed class TimewarpedUltralisk : CombatEffect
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
}
