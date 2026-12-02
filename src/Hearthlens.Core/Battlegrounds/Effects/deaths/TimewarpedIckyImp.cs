namespace Hearthlens.Core.Battlegrounds.Effects.Deaths;

/// <summary>
/// Timewarped Icky Imp (BG34_Giant_674): "Deathrattle: Summon 2 Imps with this minion's maximum stats."
/// Golden: Summon 4 Imps.
/// </summary>
[CardEffect("BG34_Giant_674")]
internal sealed class TimewarpedIckyImp : CombatEffect
{
    public override void Deathrattle(Fight fight, Unit self)
    {
        var imp = Tokens.Make(Tokens.ImpId, Math.Max(1, self.Attack), Math.Max(1, self.MaxHealth), Tribe.None);
        fight.SummonAt(self, imp, self.Pick(2, 4));
    }
}
