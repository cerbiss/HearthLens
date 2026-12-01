namespace Hearthlens.Core.Battlegrounds.Effects.Deaths;

/// <summary>
/// Timewarped Caretaker (BG34_Giant_618): "Deathrattle: Summon five 1/1 Skeletons. Any that don't fit give your Undead
/// +1 Attack this game (wherever they are)." Golden: ten Skeletons.
/// </summary>
[CardEffect("BG34_Giant_618")]
internal sealed class TimewarpedCaretaker : CombatEffect
{
    public override void Deathrattle(Fight fight, Unit self)
    {
        var count = self.Pick(5, 10);
        var summoned = fight.SummonAt(self, Tokens.Skeleton(), count);
        var overflow = count - summoned.Count;
        if (overflow > 0)
        {
            DeathKit.BuffAll(fight, self.Side, Tribe.Undead, overflow, 0);
            self.Side.AddSummonBuff(Tribe.Undead, overflow, 0);
        }
    }
}
