namespace Hearthlens.Core.Battlegrounds.Effects.Ongoing;

/// <summary>
/// Timewarped Hyena (BG34_Giant_581): "Whenever a friendly Beast dies, gain +2/+2 permanently." Golden: +4/+4.
/// </summary>
[CardEffect("BG34_Giant_581")]
internal sealed class TimewarpedHyena : CombatEffect
{
    public override void AfterFriendlyDeath(Fight fight, Unit self, Unit dead)
    {
        if (dead.Is(Tribe.Beast))
        {
            var amount = self.Pick(2, 4);
            fight.Buff(self, amount, amount);
        }
    }
}
