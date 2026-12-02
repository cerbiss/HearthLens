namespace Hearthlens.Core.Battlegrounds.Effects.Ongoing;

/// <summary>
/// Boom Squad (BG27_Reward_502): "Avenge (3): Deal 10 damage to the highest-Health enemy minion."
/// </summary>
[CardEffect("BG27_Reward_502")]
internal sealed class BoomSquad : AvengeEffect
{
    protected override int Threshold(Unit self) => 3;

    protected override void Avenge(Fight fight, Unit self)
    {
        if (fight.Best(fight.Alive(self.Enemy), u => u.Health) is { } target)
        {
            fight.DealDamage(null, target, 10);
        }
    }
}
