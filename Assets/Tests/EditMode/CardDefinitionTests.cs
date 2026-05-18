using System.IO;
using System.Linq;
using NUnit.Framework;
using Rounds2.Cards;

namespace Rounds2.Tests.EditMode
{
    public sealed class CardDefinitionTests
    {
        [Test]
        public void CatalogDefinesFullMvpCardList()
        {
            CollectionAssert.AreEqual(
                new[]
                {
                    "BurstShot",
                    "FastReload",
                    "LongShield",
                    "ShieldCoolant",
                    "QuickRounds",
                    "Barrage",
                    "GiantBullet",
                    "GlassCannon",
                    "Bouncy",
                    "Giant",
                    "Vampire"
                },
                CardCatalog.All.Select(card => card.Id.ToString()).ToArray());

            CardDefinition burst = CardCatalog.Get(CardId.BurstShot);
            Assert.AreEqual("バースト", burst.Name);
            Assert.AreEqual("burst +2, mag +3, damage -60%, reload +0.25s", burst.Effect);
            Assert.AreEqual(CardCategory.ShotCount, burst.Category);
            Assert.AreEqual(CardStacking.Cumulative, burst.Stacking);
            Assert.AreEqual(2, burst.BurstCountDelta);
            Assert.AreEqual(3, burst.MagazineSizeDelta);

            CardDefinition reload = CardCatalog.Get(CardId.FastReload);
            Assert.AreEqual(CardCategory.Reload, reload.Category);
            Assert.AreEqual(0.3f, reload.ReloadMultiplier, 0.001f);

            CollectionAssert.DoesNotContain(CardCatalog.All.Select(card => card.Id).ToArray(), CardId.SplitShot);
            CollectionAssert.DoesNotContain(CardCatalog.All.Select(card => card.Id).ToArray(), CardId.HeavyRounds);
            CollectionAssert.DoesNotContain(CardCatalog.All.Select(card => card.Id).ToArray(), CardId.Ricochet);
        }

        [Test]
        public void RewardDeckUsesCatalogOrder()
        {
            CollectionAssert.AreEqual(
                CardCatalog.All.Select(card => card.Id),
                CardRewardDeck.Cards);
        }

        [Test]
        public void CardTextAndLoadoutUseCardDefinitions()
        {
            string cardTextSource = File.ReadAllText("Assets/Scripts/Cards/CardText.cs");
            string loadoutSource = File.ReadAllText("Assets/Scripts/Cards/PlayerCardCollection.cs");

            Assert.IsTrue(cardTextSource.Contains("CardCatalog.Get(card)"));
            Assert.IsTrue(loadoutSource.Contains("CardCatalog.Get(card)"));
            Assert.IsFalse(cardTextSource.Contains("CardId.BurstShot =>"));
            Assert.IsFalse(loadoutSource.Contains("case CardId."));
        }
    }
}
