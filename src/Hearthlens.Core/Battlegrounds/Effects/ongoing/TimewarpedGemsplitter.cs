using Hearthlens.Core.Battlegrounds.Effects.Attack;

namespace Hearthlens.Core.Battlegrounds.Effects.Ongoing;

/// <summary>
/// Timewarped Gemsplitter (BG34_Giant_644): "Divine Shield. After a friendly minion loses Divine Shield, your Blood Gems
/// give an extra +1 Attack this game." Golden: +2 Attack.
/// </summary>
[CardEffect("BG34_Giant_644")]
internal sealed class TimewarpedGemsplitter : CombatEffect
{
    public override void OnFriendlyShieldLost(Fight fight, Unit self, Unit unit)
    {
        self.Side.AddCounter(BloodGems.AttackTag, self.Pick(1, 2));
    }
}
