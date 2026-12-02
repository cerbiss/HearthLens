namespace Hearthlens.Core.Battlegrounds.Effects.Attack;

/// <summary>
/// Timewarped Murcules (BG34_Giant_207): "Divine Shield. Whenever this kills a minion, give the left-most minion in
/// your hand +4/+4." Golden: +8/+8. Needs the owner's hand.
/// </summary>
[CardEffect("BG34_Giant_207")]
internal sealed class TimewarpedMurcules : CombatEffect
{
    public override bool NeedsHand => true;

    public override void AfterKill(Fight fight, Unit self, Unit victim)
    {
        var hand = self.Side.Hand;
        if (hand.Count == 0)
        {
            return;
        }

        var amount = self.Pick(4, 8);
        hand[0] = hand[0] with
        {
            Attack = hand[0].Attack + amount,
            Health = hand[0].Health + amount,
            MaxHealth = Math.Max(0, hand[0].MaxHealth + amount),
        };
    }
}
