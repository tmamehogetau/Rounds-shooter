using NUnit.Framework;
using Rounds2.Cards;
using Rounds2.Config;
using System;
using System.Reflection;
using UnityEngine;

namespace Rounds2.Tests.EditMode
{
    public sealed class CardLoadoutTests
    {
        [Test]
        public void CollectionBuildsStackedCombatStats()
        {
            PlayerCardCollection cards = new();

            cards.Grant(CardId.FastReload);
            cards.Grant(CardId.LongShield);
            cards.Grant(CardId.BurstShot);
            cards.Grant(CardId.BurstShot);
            cards.Grant(CardId.ShieldCoolant);
            cards.Grant(CardId.QuickRounds);

            CombatCardStats stats = cards.BuildStats();

            Assert.AreEqual(CombatTuning.MagazineSize + 6, stats.MagazineSize);
            Assert.AreEqual(CombatTuning.ReloadSeconds * 0.3f + 0.75f, stats.ReloadSeconds, 0.001f);
            Assert.AreEqual(CombatTuning.ShieldActiveSeconds + 0.2f, stats.ShieldActiveSeconds, 0.001f);
            Assert.AreEqual(CombatTuning.ShieldCooldownSeconds * 0.7f + 0.25f, stats.ShieldCooldownSeconds, 0.001f);
            Assert.AreEqual(5, stats.ShotProfile.BurstCount);
            Assert.AreEqual(1, stats.ShotProfile.ProjectileCount);
            Assert.AreEqual(0f, stats.ShotProfile.SpreadAngleDegrees, 0.001f);
            Assert.AreEqual(5, stats.ShotProfile.AmmoCost);
            Assert.AreEqual(0.16f, stats.ShotProfile.DamageMultiplier, 0.001f);
            Assert.AreEqual(2.5f, stats.ShotProfile.SpeedMultiplier, 0.001f);
            Assert.AreEqual(130, stats.MaxHealth);
            Assert.Greater(stats.BodyScale, CombatCardStats.Base.BodyScale);
        }

        [Test]
        public void LoadoutExposesGrantedCardsAndClearsThem()
        {
            GameObject player = new("Player");
            PlayerCardLoadout loadout = player.AddComponent<PlayerCardLoadout>();

            loadout.Grant(CardId.BurstShot);
            loadout.Grant(CardId.FastReload);

            CollectionAssert.AreEqual(new[] { CardId.BurstShot, CardId.FastReload }, loadout.Cards);

            loadout.Clear();

            Assert.AreEqual(0, loadout.Cards.Count);
            UnityEngine.Object.DestroyImmediate(player);
        }

        [Test]
        public void RewardDeckCyclesThroughPrototypeCards()
        {
            Assert.AreEqual(CardId.BurstShot, CardRewardDeck.NextForLoss(0));
            Assert.AreEqual(CardId.FastReload, CardRewardDeck.NextForLoss(1));
            Assert.AreEqual(CardId.LongShield, CardRewardDeck.NextForLoss(2));
            Assert.AreEqual(CardId.ShieldCoolant, CardRewardDeck.NextForLoss(3));
            Assert.AreEqual(CardId.QuickRounds, CardRewardDeck.NextForLoss(4));
            Assert.AreEqual(CardId.Barrage, CardRewardDeck.NextForLoss(5));
            Assert.AreEqual(CardId.GiantBullet, CardRewardDeck.NextForLoss(6));
            Assert.AreEqual(CardId.GlassCannon, CardRewardDeck.NextForLoss(7));
            Assert.AreEqual(CardId.Bouncy, CardRewardDeck.NextForLoss(8));
            Assert.AreEqual(CardId.Giant, CardRewardDeck.NextForLoss(9));
            Assert.AreEqual(CardId.Vampire, CardRewardDeck.NextForLoss(10));
            Assert.AreEqual(CardId.BurstShot, CardRewardDeck.NextForLoss(11));
        }

        [Test]
        public void RewardDeckDoesNotOfferStandaloneAmmoCards()
        {
            string source = System.IO.File.ReadAllText("Assets/Scripts/Cards/CardRewardDeck.cs");

            Assert.IsFalse(source.Contains("ExtraAmmo"));
        }

        [Test]
        public void ShotProfileKeepsProjectileCapsHighAndUsesExplicitDamageMultipliers()
        {
            PlayerCardCollection cards = new();
            for (int i = 0; i < 20; i++)
            {
                cards.Grant(CardId.BurstShot);
                cards.Grant(CardId.Barrage);
            }

            ShotProfile profile = cards.BuildStats().ShotProfile;

            Assert.AreEqual(15, profile.BurstCount);
            Assert.AreEqual(30, profile.ProjectileCount);
            Assert.AreEqual(90f, profile.SpreadAngleDegrees, 0.001f);
            Assert.AreEqual(450, profile.AmmoCost);
            Assert.AreEqual(ShotProfile.MinDamageMultiplier, profile.DamageMultiplier, 0.001f);
        }

        [Test]
        public void ShotCountCardsApplyExplicitMagazineDeltas()
        {
            PlayerCardCollection cards = new();

            cards.Grant(CardId.BurstShot);
            cards.Grant(CardId.Barrage);

            CombatCardStats stats = cards.BuildStats();

            Assert.AreEqual(15, stats.ShotProfile.AmmoCost);
            Assert.AreEqual(CombatTuning.MagazineSize + 8, stats.MagazineSize);
        }

        [Test]
        public void NewCardsBuildProjectileDefenseAndStackingStats()
        {
            PlayerCardCollection cards = new();
            cards.Grant(CardId.Barrage);
            cards.Grant(CardId.GiantBullet);
            cards.Grant(CardId.GlassCannon);
            cards.Grant(CardId.Bouncy);
            cards.Grant(CardId.Giant);
            cards.Grant(CardId.Vampire);

            CombatCardStats stats = cards.BuildStats();

            Assert.AreEqual(5, stats.ShotProfile.ProjectileCount);
            Assert.AreEqual(32f, stats.ShotProfile.SpreadAngleDegrees, 0.001f);
            Assert.AreEqual(2, GetIntProperty(stats, "ProjectileBounces"));
            Assert.AreEqual(0.75f, stats.ShotProfile.DamageMultiplier, 0.001f);
            Assert.AreEqual(1.25f, stats.ShotProfile.ProjectileScaleMultiplier, 0.001f);
            Assert.AreEqual(105, stats.MaxHealth);
            Assert.AreEqual(0.75f, stats.LifeStealPercent, 0.001f);
            Assert.AreEqual(0.515625f, stats.BodyScale, 0.001f);
        }

        private static int GetIntProperty(CombatCardStats stats, string propertyName)
        {
            PropertyInfo property = typeof(CombatCardStats).GetProperty(propertyName);
            Assert.IsNotNull(property);
            return (int)property.GetValue(stats);
        }
    }
}
