namespace Hearthlens.Core.Battlegrounds.Effects.Ongoing;

/// <summary>
/// Timewarped Grease Bot (BG34_Giant_656): "Divine Shield. After a friendly minion loses Divine Shield, give your
/// minions +3/+3 permanently." Golden: +6/+6.
/// </summary>
[CardEffect("BG34_Giant_656")]
internal sealed class TimewarpedGreaseBot : CombatEffect
{
    public override void OnFriendlyShieldLost(Fight fight, Unit self, Unit unit)
    {
        var amount = self.Pick(3, 6);
        foreach (var friendly in fight.Alive(self.Side))
        {
            fight.Buff(friendly, amount, amount);
        }
    }
}
