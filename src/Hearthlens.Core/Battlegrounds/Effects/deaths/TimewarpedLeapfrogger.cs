namespace Hearthlens.Core.Battlegrounds.Effects.Deaths;

/// <summary>
/// Timewarped Leapfrogger (BG34_Giant_031): "Taunt, Reborn. Deathrattle: Give a friendly Beast +1/+1 and this
/// Deathrattle." Golden: +2/+2.
/// </summary>
[CardEffect("BG34_Giant_031")]
internal sealed class TimewarpedLeapfrogger : CombatEffect
{
    public override void Deathrattle(Fight fight, Unit self)
    {
        if (fight.RandomOf(fight.Alive(self.Side, Tribe.Beast)) is not { } target)
        {
            return;
        }

        var amount = self.Pick(1, 2);
        fight.Buff(target, amount, amount);
        target.AddEffect(this);
    }
}
