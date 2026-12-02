namespace Hearthlens.Core.Battlegrounds.Effects.Deaths;

/// <summary>
/// Sneed's New Shredder (BG21_HERO_030t): "Deathrattle: Summon the highest-Health minion from your hand and give it
/// Divine Shield for this combat." Golden: "Summon the 2 highest-Health minions..." Needs the owner's hand.
/// </summary>
[CardEffect("BG21_HERO_030t")]
internal sealed class SneedsNewShredder : CombatEffect
{
    public override bool NeedsHand => true;

    public override void Deathrattle(Fight fight, Unit self)
    {
        var hand = self.Side.Hand;
        var place = self;
        for (var n = 0; n < self.Pick(1, 2) && !self.Side.IsFull; n++)
        {
            var index = HighestHealth(hand, fight);
            if (index < 0)
            {
                return;
            }

            var minion = hand[index];
            hand.RemoveAt(index);
            var summoned = fight.SummonAt(place.IsOnBoard ? place : self, minion);
            if (summoned is null)
            {
                return;
            }

            fight.GiveKeywords(summoned, Keyword.DivineShield);
            place = summoned;
        }
    }

    private static int HighestHealth(List<SimMinion> hand, Fight fight)
    {
        int best = -1, ties = 0;
        for (var i = 0; i < hand.Count; i++)
        {
            if (best < 0 || hand[i].Health > hand[best].Health)
            {
                best = i;
                ties = 1;
            }
            else if (hand[i].Health == hand[best].Health && fight.Random.Next(++ties) == 0)
            {
                best = i;
            }
        }

        return best;
    }
}
