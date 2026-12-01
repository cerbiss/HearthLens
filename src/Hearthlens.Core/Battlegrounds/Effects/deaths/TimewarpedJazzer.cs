using Hearthlens.Core.Battlegrounds.Effects.Attack;

namespace Hearthlens.Core.Battlegrounds.Effects.Deaths;

/// <summary>
/// Timewarped Jazzer (BG34_Giant_306): "Deathrattle: Your Blood Gems give an extra +2 Health this game." Golden: +4.
/// </summary>
[CardEffect("BG34_Giant_306")]
internal sealed class TimewarpedJazzer : CombatEffect
{
    public override void Deathrattle(Fight fight, Unit self)
    {
        self.Side.AddCounter(BloodGems.HealthTag, self.Pick(2, 4));
    }
}
