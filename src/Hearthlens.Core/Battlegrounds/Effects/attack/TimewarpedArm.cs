namespace Hearthlens.Core.Battlegrounds.Effects.Attack;

/// <summary>
/// Timewarped Arm (BG34_Giant_027): "Whenever a friendly minion is attacked, give it +8 Attack permanently."
/// Golden: +16 Attack.
/// </summary>
[CardEffect("BG34_Giant_027")]
internal sealed class TimewarpedArm : CombatEffect
{
    public override void OnFriendlyAttacked(Fight fight, Unit self, Unit defender, Unit attacker)
    {
        fight.Buff(defender, self.Pick(8, 16), 0);
    }
}
