namespace Hearthlens.Core.Battlegrounds.Effects.Ongoing;

/// <summary>
/// Tumbling Disaster (BG28_Reward_505): "Whenever you summon a minion in combat, give it +4/+4. Avenge (4): Improve
/// this permanently."
/// </summary>
[CardEffect("BG28_Reward_505")]
internal sealed class TumblingDisaster : AvengeEffect
{
    private const string BuffKey = "BG28_Reward_505.Buff";

    protected override int Threshold(Unit self) => 4;

    public override void WheneverFriendlySummoned(Fight fight, Unit self, Unit summoned)
    {
        var buff = Math.Max(4, self.Side.Counter(BuffKey) == 0 ? 4 : self.Side.Counter(BuffKey));
        fight.Buff(summoned, buff, buff);
    }

    protected override void Avenge(Fight fight, Unit self)
    {
        var current = self.Side.Counter(BuffKey);
        self.Side.SetCounter(BuffKey, (current == 0 ? 4 : current) + 1);
    }
}
