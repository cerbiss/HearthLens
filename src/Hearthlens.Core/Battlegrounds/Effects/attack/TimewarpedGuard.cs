namespace Hearthlens.Core.Battlegrounds.Effects.Attack;

/// <summary>
/// Timewarped Guard (BG34_Giant_068): "Divine Shield. Rally: Give a different friendly minion Divine Shield permanently."
/// Golden: 2 different friendly minions.
/// </summary>
[CardEffect("BG34_Giant_068")]
internal sealed class TimewarpedGuard : CombatEffect
{
    public override void OnAttack(Fight fight, Unit self, Unit target)
    {
        foreach (var unit in fight.RandomDistinct(fight.Alive(self.Side, except: self), self.Pick(1, 2)))
        {
            fight.GiveKeywords(unit, Keyword.DivineShield);
        }
    }
}
