namespace Hearthlens.Core.Battlegrounds.Effects.Ongoing;

/// <summary>
/// Timewarped Tamuzo (BG34_Giant_595): "After you summon a minion in combat, double its stats." Golden: triple.
/// </summary>
[CardEffect("BG34_Giant_595")]
internal sealed class TimewarpedTamuzo : CombatEffect
{
    public override void AfterFriendlySummoned(Fight fight, Unit self, Unit summoned)
    {
        var factor = self.Pick(2, 3) - 1;
        fight.Buff(summoned, summoned.Attack * factor, summoned.Health * factor);
    }
}
