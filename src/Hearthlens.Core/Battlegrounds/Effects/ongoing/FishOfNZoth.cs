namespace Hearthlens.Core.Battlegrounds.Effects.Ongoing;

/// <summary>
/// Fish of N'Zoth (TB_BaconShop_HP_105t): "After a different friendly Deathrattle minion dies in combat, gain its
/// Deathrattle." Golden: "... gain its Deathrattle twice."
/// </summary>
[CardEffect("TB_BaconShop_HP_105t")]
internal sealed class FishOfNZoth : CombatEffect
{
    public override void AfterFriendlyDeath(Fight fight, Unit self, Unit dead)
    {
        if (ReferenceEquals(dead, self) || !dead.HasDeathrattle)
        {
            return;
        }

        for (var t = 0; t < self.Pick(1, 2); t++)
        {
            foreach (var effect in dead.Effects)
            {
                if ((effect.Hooks & Hook.Deathrattle) != 0)
                {
                    self.AddEffect(effect);
                }
            }
        }
    }
}
