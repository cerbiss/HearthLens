namespace Hearthlens.Core.Battlegrounds.Effects.Ongoing;

/// <summary>
/// Turbulent Tombs (BG27_Reward_803): "Get a copy of '0'. Your Deathrattles trigger an extra time."
/// </summary>
[CardEffect("BG27_Reward_803")]
internal sealed class TurbulentTombs : CombatEffect
{
    public override int ExtraDeathrattles(Fight fight, Unit self) => 1;
}
