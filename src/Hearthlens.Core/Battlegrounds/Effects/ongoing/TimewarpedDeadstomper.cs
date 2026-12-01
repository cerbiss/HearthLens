namespace Hearthlens.Core.Battlegrounds.Effects.Ongoing;

/// <summary>
/// Timewarped Deadstomper (BG34_Giant_654): "After you summon a minion, give your minions +4 Attack permanently."
/// Golden: +8 Attack.
/// </summary>
[CardEffect("BG34_Giant_654")]
internal sealed class TimewarpedDeadstomper : CombatEffect
{
    public override void AfterFriendlySummoned(Fight fight, Unit self, Unit summoned)
    {
        var attack = self.Pick(4, 8);
        foreach (var unit in fight.Alive(self.Side))
        {
            fight.Buff(unit, attack, 0);
        }
    }
}
