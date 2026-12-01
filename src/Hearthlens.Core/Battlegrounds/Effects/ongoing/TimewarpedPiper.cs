using Hearthlens.Core.Battlegrounds.Effects.Attack;

namespace Hearthlens.Core.Battlegrounds.Effects.Ongoing;

/// <summary>
/// Timewarped Piper (BG34_Giant_069): "Whenever this takes damage, your Blood Gems give an extra +1 Attack this game.
/// (3 times per combat.)" Golden: +2 Attack.
/// </summary>
[CardEffect("BG34_Giant_069")]
internal sealed class TimewarpedPiper : CombatEffect
{
    public override void OnDamaged(Fight fight, Unit self, Unit? source, int amount)
    {
        if (self.Counter >= 3)
        {
            return;
        }

        self.Counter++;
        self.Side.AddCounter(BloodGems.AttackTag, self.Pick(1, 2));
    }
}
