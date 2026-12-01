namespace Hearthlens.Core.Battlegrounds.Effects.Ongoing;

/// <summary>
/// Timewarped Jelly Belly (BG34_Giant_024): "After a friendly minion is Reborn, give your minions +2/+2 permanently."
/// Golden: +4/+4.
/// </summary>
[CardEffect("BG34_Giant_024")]
internal sealed class TimewarpedJellyBelly : CombatEffect
{
    public override void AfterFriendlyReborn(Fight fight, Unit self, Unit reborn)
    {
        var amount = self.Pick(2, 4);
        foreach (var unit in fight.Alive(self.Side))
        {
            fight.Buff(unit, amount, amount);
        }
    }
}
