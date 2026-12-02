namespace Hearthlens.Core.Battlegrounds.Effects.Ongoing;

/// <summary>
/// Timewarped Jungle King (BG34_PreMadeChamp_004): "Stealth. After you summon a Beast, give it +4/+3. Improves after
/// you cast a spell." Golden: +8/+6. Spell-improvement scaling is not modeled.
/// </summary>
[CardEffect("BG34_PreMadeChamp_004")]
internal sealed class TimewarpedJungleKing : CombatEffect
{
    public override void AfterFriendlySummoned(Fight fight, Unit self, Unit summoned)
    {
        if (summoned.Is(Tribe.Beast))
        {
            fight.Buff(summoned, self.Pick(4, 8), self.Pick(3, 6));
        }
    }
}
