namespace Hearthlens.Core.Battlegrounds.Effects.Ongoing;

/// <summary>
/// Echoes of Argus (BG27_Anomaly_802): "Your Battlecries and Deathrattles trigger an extra time."
/// </summary>
[CardEffect("BG27_Anomaly_802")]
internal sealed class EchoesOfArgus : CombatEffect
{
    public override int ExtraDeathrattles(Fight fight, Unit self) => 1;
}
