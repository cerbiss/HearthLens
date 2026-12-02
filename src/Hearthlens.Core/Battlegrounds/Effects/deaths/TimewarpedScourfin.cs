namespace Hearthlens.Core.Battlegrounds.Effects.Deaths;

/// <summary>
/// Timewarped Scourfin (BG34_Giant_017): "Taunt. Deathrattle: Give a random minion in your hand +7/+7 and summon it for
/// this combat only." Golden: +14/+14. Needs the owner's hand.
/// </summary>
[CardEffect("BG34_Giant_017")]
internal sealed class TimewarpedScourfin : CombatEffect
{
    public override bool NeedsHand => true;

    public override void Deathrattle(Fight fight, Unit self)
    {
        var hand = self.Side.Hand;
        if (hand.Count == 0)
        {
            return;
        }

        var index = fight.Random.Next(hand.Count);
        var buff = self.Pick(7, 14);
        var minion = hand[index] with
        {
            Attack = hand[index].Attack + buff,
            Health = hand[index].Health + buff,
            MaxHealth = Math.Max(0, hand[index].MaxHealth + buff),
        };
        hand.RemoveAt(index);
        fight.SummonAt(self, minion);
    }
}
