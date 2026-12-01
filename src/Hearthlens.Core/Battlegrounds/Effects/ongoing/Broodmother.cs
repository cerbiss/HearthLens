namespace Hearthlens.Core.Battlegrounds.Effects.Ongoing;

/// <summary>
/// Broodmother (BG22_HERO_305p): "Avenge (4): Summon a 1/1 Whelp that attacks immediately. Improve this by +1/+1."
/// </summary>
[CardEffect("BG22_HERO_305p")]
internal sealed class Broodmother : AvengeEffect
{
    private const string AttackKey = "BG22_HERO_305p.Attack";
    private const string HealthKey = "BG22_HERO_305p.Health";

    protected override int Threshold(Unit self) => 4;

    protected override void Avenge(Fight fight, Unit self)
    {
        var attack = Math.Max(1, self.Side.Counter(AttackKey) == 0 ? 1 : self.Side.Counter(AttackKey));
        var health = Math.Max(1, self.Side.Counter(HealthKey) == 0 ? 1 : self.Side.Counter(HealthKey));
        var whelp = fight.Summon(self.Side, Tokens.Make(Tokens.OnyxianWhelpId, attack, health, Tribe.Dragon), self.Side.Count);
        self.Side.SetCounter(AttackKey, attack + 1);
        self.Side.SetCounter(HealthKey, health + 1);
        if (whelp is not null)
        {
            fight.AttackSoon(whelp);
        }
    }
}
