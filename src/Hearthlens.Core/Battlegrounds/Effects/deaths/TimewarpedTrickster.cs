namespace Hearthlens.Core.Battlegrounds.Effects.Deaths;

/// <summary>
/// Timewarped Trickster (BG34_Giant_010): "Deathrattle: Give this minion's maximum stats to another friendly minion."
/// Golden: twice.
/// </summary>
[CardEffect("BG34_Giant_010")]
internal sealed class TimewarpedTrickster : CombatEffect
{
    public override void Deathrattle(Fight fight, Unit self)
    {
        var candidates = fight.Alive(self.Side);
        if (candidates.Count == 0)
        {
            return;
        }

        var amount = self.Pick(1, 2);
        var target = fight.RandomOf(candidates);
        if (target is null)
        {
            return;
        }

        fight.Buff(target, Math.Max(0, self.Attack) * amount, Math.Max(0, self.MaxHealth) * amount);
    }
}
