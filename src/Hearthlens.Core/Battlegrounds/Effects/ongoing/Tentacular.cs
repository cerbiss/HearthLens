namespace Hearthlens.Core.Battlegrounds.Effects.Ongoing;

/// <summary>
/// Tentacular (BG23_HERO_201p): "When you have space in combat, summon a 2/2 Tentacle with Taunt."
/// Gains +1/+1 after you sell a minion - uses script data when available.
/// </summary>
[CardEffect("BG23_HERO_201p")]
internal sealed class Tentacular : CombatEffect
{
    public override void OnFightStart(Fight fight, Unit self) => TrySummon(fight, self);

    public override void AfterFriendlyDeath(Fight fight, Unit self, Unit dead) => TrySummon(fight, self);

    private static void TrySummon(Fight fight, Unit self)
    {
        var attack = 2 + Math.Max(0, self.Counter);
        var health = 2 + Math.Max(0, self.Counter2);
        while (!self.Side.IsFull)
        {
            fight.Summon(self.Side, Tokens.Make(Tokens.OzumatsTentacleId, attack, health, Tribe.Beast, keywords: Keyword.Taunt), self.Side.Count);
        }
    }
}
