namespace Hearthlens.Core.Battlegrounds.Effects.Ongoing;

/// <summary>
/// Sprout It Out! (TB_BaconShop_HP_107): "Give +1/+2 and Taunt to minions you summon during combat."
/// </summary>
[CardEffect("TB_BaconShop_HP_107")]
internal sealed class SproutItOut : CombatEffect
{
    public override void AfterFriendlySummoned(Fight fight, Unit self, Unit summoned)
    {
        fight.Buff(summoned, 1, 2);
        fight.GiveKeywords(summoned, Keyword.Taunt);
    }
}
