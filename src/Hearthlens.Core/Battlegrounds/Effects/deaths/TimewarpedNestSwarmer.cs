namespace Hearthlens.Core.Battlegrounds.Effects.Deaths;

/// <summary>
/// Timewarped Nest Swarmer (BG34_Giant_687): "Battlecry, Deathrattle, and Rally: Your Beetles have +2/+2 this game.
/// Summon a 2/2 Beetle." Golden: +4/+4 and two 2/2 Beetles. Battlecry is pre-combat; Rally and Deathrattle are
/// simulated.
/// </summary>
[CardEffect("BG34_Giant_687")]
internal sealed class TimewarpedNestSwarmer : CombatEffect
{
    public override void OnAttack(Fight fight, Unit self, Unit target) => Trigger(fight, self);

    public override void Deathrattle(Fight fight, Unit self) => Trigger(fight, self);

    private static void Trigger(Fight fight, Unit self)
    {
        var amount = self.Pick(2, 4);
        Beetles.Improve(fight, self.Side, amount, amount);
        Beetles.Summon(fight, self, self.Pick(1, 2));
    }
}
