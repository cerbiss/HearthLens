namespace Hearthlens.Core.Battlegrounds.Effects.Ongoing;

/// <summary>
/// Rallying Cry (BG33_Reward_021): "Get a copy of '0'. Your Rallies trigger an extra time."
/// </summary>
[CardEffect("BG33_Reward_021")]
internal sealed class RallyingCry : CombatEffect
{
    public override void OnFriendlyAttack(Fight fight, Unit self, Unit attacker, Unit target)
    {
        if ((attacker.Hooks & Hook.Attack) == 0)
        {
            return;
        }

        foreach (var effect in attacker.Effects)
        {
            if ((effect.Hooks & Hook.Attack) != 0)
            {
                effect.OnAttack(fight, attacker, target);
            }
        }
    }
}
