namespace Hearthlens.Core.Battlegrounds.Effects.Ongoing;

/// <summary>
/// Stable Amalgamation (BG28_Reward_518): "Avenge (7): When you have space, summon a 50/50 Amalgam."
/// </summary>
[CardEffect("BG28_Reward_518")]
internal sealed class StableAmalgamation : AvengeEffect
{
    protected override int Threshold(Unit self) => 7;

    protected override void Avenge(Fight fight, Unit self)
    {
        if (!self.Side.IsFull)
        {
            fight.Summon(self.Side, Tokens.Make(Tokens.AmalgamId, 50, 50, Tribe.All), self.Side.Count);
        }
    }
}
