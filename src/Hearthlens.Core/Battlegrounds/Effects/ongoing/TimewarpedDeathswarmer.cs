namespace Hearthlens.Core.Battlegrounds.Effects.Ongoing;

/// <summary>
/// Timewarped Deathswarmer (BG34_Giant_081): "Whenever this takes damage, your Undead have +1 Attack this game
/// (wherever they are)." Golden: +2 Attack.
/// </summary>
[CardEffect("BG34_Giant_081")]
internal sealed class TimewarpedDeathswarmer : CombatEffect
{
    public override void OnDamaged(Fight fight, Unit self, Unit? source, int amount)
    {
        var attack = self.Pick(1, 2);
        Deaths.DeathKit.BuffAll(fight, self.Side, Tribe.Undead, attack, 0);
        self.Side.AddSummonBuff(Tribe.Undead, attack, 0);
    }
}
