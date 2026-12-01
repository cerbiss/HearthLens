using Hearthlens.Core.Battlegrounds.Effects.Attack;

namespace Hearthlens.Core.Battlegrounds.Effects.Deaths;

/// <summary>
/// Timewarped Bristler (BG34_Giant_104): "Deathrattle: Give this minion's Blood Gems to 2 different friendly Quilboar."
/// Golden: twice. Approximation: play Blood Gems.Value (from owner's bonus) onto each target.
/// </summary>
[CardEffect("BG34_Giant_104")]
internal sealed class TimewarpedBristler : CombatEffect
{
    public override void Deathrattle(Fight fight, Unit self)
    {
        var targets = fight.RandomDistinct(fight.Alive(self.Side, Tribe.Quilboar), self.Pick(2, 2));
        // Apply once per "give" - golden says "twice" in text but also says "twice" again? Check: "Golden: Deathrattle: Give this minion's Blood Gems to 2 different friendly Quilboar, twice." so 2 times the action? Or give to 4? "to 2 different friendly Quilboar, twice" means twice. So total 4 targets? Or 2 targets twice.
        var repeats = self.Golden ? 2 : 1;
        for (var r = 0; r < repeats; r++)
        {
            foreach (var t in targets)
            {
                BloodGems.Play(fight, self, t, 1);
            }
        }
    }
}
