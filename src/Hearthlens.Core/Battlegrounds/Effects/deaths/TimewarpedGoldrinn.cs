namespace Hearthlens.Core.Battlegrounds.Effects.Deaths;

/// <summary>
/// Timewarped Goldrinn (BG34_Giant_362): "Deathrattle: Your Beasts have +4/+4 this game (wherever they are)."
/// Golden: +8/+8.
/// </summary>
[CardEffect("BG34_Giant_362")]
internal sealed class TimewarpedGoldrinn : CombatEffect
{
    public override void Deathrattle(Fight fight, Unit self)
    {
        var (attack, health) = (self.Pick(4, 8), self.Pick(4, 8));
        DeathKit.BuffAll(fight, self.Side, Tribe.Beast, attack, health);
        self.Side.AddSummonBuff(Tribe.Beast, attack, health);
    }
}
