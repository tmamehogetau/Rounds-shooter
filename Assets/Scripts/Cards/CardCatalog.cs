using System;
using System.Collections.Generic;

namespace Rounds2.Cards
{
    public static class CardCatalog
    {
        private static readonly CardDefinition[] Definitions =
        {
            new(
                CardId.BurstShot,
                "バースト",
                "burst +2, mag +3, damage -60%, reload +0.25s",
                CardCategory.ShotCount,
                CardStacking.Cumulative,
                burstCountDelta: 2,
                magazineSizeDelta: 3,
                reloadSecondsDelta: 0.25f,
                projectileDamageMultiplier: 0.4f),
            new(
                CardId.FastReload,
                "クイックリロード",
                "reload -70%",
                CardCategory.Reload,
                CardStacking.Cumulative,
                reloadMultiplier: 0.3f),
            new(
                CardId.LongShield,
                "パワーシールド",
                "shield +0.2s, cooldown +0.25s",
                CardCategory.Defense,
                CardStacking.Cumulative,
                shieldActiveSecondsDelta: 0.2f,
                shieldCooldownSecondsDelta: 0.25f),
            new(
                CardId.ShieldCoolant,
                "ディフェンダー",
                "shield cooldown -30%, max hp +30",
                CardCategory.Defense,
                CardStacking.Cumulative,
                shieldCooldownMultiplier: 0.7f,
                maxHealthDelta: 30),
            new(
                CardId.QuickRounds,
                "クイックショット",
                "bullet speed +150%, reload +0.25s",
                CardCategory.Projectile,
                CardStacking.Cumulative,
                reloadSecondsDelta: 0.25f,
                projectileSpeedMultiplier: 2.5f),
            new(
                CardId.Barrage,
                "弾幕",
                "projectiles +4, mag +5, damage -70%, reload +0.25s",
                CardCategory.ShotCount,
                CardStacking.Cumulative,
                projectileCountDelta: 4,
                magazineSizeDelta: 5,
                spreadAngleDegreesDelta: 32f,
                reloadSecondsDelta: 0.25f,
                projectileDamageMultiplier: 0.3f),
            new(
                CardId.GiantBullet,
                "巨大弾",
                "bullet size +25%, reload +0.25s",
                CardCategory.Projectile,
                CardStacking.Cumulative,
                reloadSecondsDelta: 0.25f,
                projectileScaleMultiplier: 1.25f),
            new(
                CardId.GlassCannon,
                "グラスキャノン",
                "damage +100%, hp x0.5, reload +0.25s",
                CardCategory.Projectile,
                CardStacking.Cumulative,
                reloadSecondsDelta: 0.25f,
                projectileDamageMultiplier: 2f,
                maxHealthMultiplier: 0.5f),
            new(
                CardId.Bouncy,
                "バウンシー",
                "bounce +2, damage +25%, reload +0.25s",
                CardCategory.Projectile,
                CardStacking.Cumulative,
                reloadSecondsDelta: 0.25f,
                projectileDamageMultiplier: 1.25f,
                projectileBounces: 2),
            new(
                CardId.Giant,
                "巨大",
                "max hp +80",
                CardCategory.Defense,
                CardStacking.Cumulative,
                maxHealthDelta: 80),
            new(
                CardId.Vampire,
                "吸血",
                "max hp +30, lifesteal +75%",
                CardCategory.Defense,
                CardStacking.Cumulative,
                maxHealthDelta: 30,
                lifeStealPercentDelta: 0.75f)
        };

        public static IReadOnlyList<CardDefinition> All => Definitions;

        public static CardDefinition Get(CardId card)
        {
            foreach (CardDefinition definition in Definitions)
            {
                if (definition.Id == card)
                {
                    return definition;
                }
            }

            throw new ArgumentOutOfRangeException(nameof(card), card, "Unknown card id.");
        }
    }
}
