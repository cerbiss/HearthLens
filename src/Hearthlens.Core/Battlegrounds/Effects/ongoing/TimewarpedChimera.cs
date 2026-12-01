namespace Hearthlens.Core.Battlegrounds.Effects.Ongoing;

/// <summary>
/// Timewarped Chimera (BG34_Giant_679): "Whenever this takes damage, give a friendly minion of each type +2/+1
/// permanently." Golden: twice.
/// </summary>
[CardEffect("BG34_Giant_679")]
internal sealed class TimewarpedChimera : CombatEffect
{
    private static readonly Tribe[] Types =
    [
        Tribe.Beast, Tribe.Demon, Tribe.Dragon, Tribe.Elemental, Tribe.Mech, Tribe.Murloc, Tribe.Naga, Tribe.Pirate,
        Tribe.Quilboar, Tribe.Undead,
    ];

    public override void OnDamaged(Fight fight, Unit self, Unit? source, int amount)
    {
        var repeats = self.Pick(1, 2);
        for (var r = 0; r < repeats; r++)
        {
            foreach (var tribe in Types)
            {
                if (fight.RandomOf(fight.Alive(self.Side, tribe)) is { } unit)
                {
                    fight.Buff(unit, 2, 1);
                }
            }
        }
    }
}
