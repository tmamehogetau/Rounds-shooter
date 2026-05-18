using System.Collections.Generic;
using UnityEngine;

namespace Rounds2.Cards
{
    public sealed class PlayerCardCollection
    {
        private readonly List<CardId> cards = new();

        public int Count => cards.Count;
        public IReadOnlyList<CardId> Cards => cards;

        public void Grant(CardId card)
        {
            cards.Add(card);
        }

        public void Clear()
        {
            cards.Clear();
        }

        public CombatCardStats BuildStats()
        {
            int magazineSize = CombatCardStats.Base.MagazineSize;
            float reloadMultiplier = 1f;
            float reloadSecondsDelta = 0f;
            float shieldActiveSeconds = CombatCardStats.Base.ShieldActiveSeconds;
            float shieldCooldownMultiplier = 1f;
            float shieldCooldownSecondsDelta = 0f;
            int projectileCount = CombatCardStats.Base.ShotProfile.ProjectileCount;
            int burstCount = CombatCardStats.Base.ShotProfile.BurstCount;
            float spreadAngleDegrees = CombatCardStats.Base.ShotProfile.SpreadAngleDegrees;
            float projectileSpeedMultiplier = CombatCardStats.Base.ShotProfile.SpeedMultiplier;
            float projectileDamageMultiplier = 1f;
            float projectileScaleMultiplier = CombatCardStats.Base.ShotProfile.ProjectileScaleMultiplier;
            int projectileBounces = CombatCardStats.Base.ProjectileBounces;
            int maxHealthDelta = 0;
            float maxHealthMultiplier = 1f;
            float lifeStealPercent = 0f;
            HashSet<CardId> appliedNonCumulativeCards = new();

            foreach (CardId card in cards)
            {
                CardDefinition definition = CardCatalog.Get(card);
                if (definition.Stacking == CardStacking.NonCumulative && !appliedNonCumulativeCards.Add(card))
                {
                    continue;
                }

                magazineSize += definition.MagazineSizeDelta;
                reloadMultiplier *= definition.ReloadMultiplier;
                reloadSecondsDelta += definition.ReloadSecondsDelta;
                shieldActiveSeconds += definition.ShieldActiveSecondsDelta;
                shieldCooldownMultiplier *= definition.ShieldCooldownMultiplier;
                shieldCooldownSecondsDelta += definition.ShieldCooldownSecondsDelta;
                burstCount += definition.BurstCountDelta;
                projectileCount += definition.ProjectileCountDelta;
                spreadAngleDegrees += definition.SpreadAngleDegreesDelta;
                projectileSpeedMultiplier *= definition.ProjectileSpeedMultiplier;
                projectileDamageMultiplier *= definition.ProjectileDamageMultiplier;
                projectileScaleMultiplier *= definition.ProjectileScaleMultiplier;
                projectileBounces += definition.ProjectileBounces;
                maxHealthDelta += definition.MaxHealthDelta;
                maxHealthMultiplier *= definition.MaxHealthMultiplier;
                lifeStealPercent += definition.LifeStealPercentDelta;
            }

            ShotProfile shotProfile = ShotProfile.Create(
                projectileCount,
                burstCount,
                spreadAngleDegrees,
                projectileSpeedMultiplier,
                projectileDamageMultiplier,
                projectileScaleMultiplier,
                projectileBounces);
            int maxHealth = Mathf.Max(1, Mathf.RoundToInt((CombatCardStats.Base.MaxHealth + maxHealthDelta) * maxHealthMultiplier));
            float bodyScale = Mathf.Clamp(0.5f + (maxHealth - CombatCardStats.Base.MaxHealth) * 0.25f / 80f, 0.3f, 2f);

            return new CombatCardStats(
                Mathf.Max(1, magazineSize),
                Mathf.Max(0.25f, CombatCardStats.Base.ReloadSeconds * reloadMultiplier + reloadSecondsDelta),
                shieldActiveSeconds,
                Mathf.Max(0.25f, CombatCardStats.Base.ShieldCooldownSeconds * shieldCooldownMultiplier + shieldCooldownSecondsDelta),
                shotProfile,
                projectileBounces,
                maxHealth,
                bodyScale,
                lifeStealPercent);
        }
    }
}
