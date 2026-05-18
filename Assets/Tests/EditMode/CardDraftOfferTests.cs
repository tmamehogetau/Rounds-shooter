using NUnit.Framework;
using Rounds2.Cards;

namespace Rounds2.Tests.EditMode
{
    public sealed class CardDraftOfferTests
    {
        [Test]
        public void CreateOffersThreeCardsStartingAtExistingCardCount()
        {
            CardDraftOffer offer = CardDraftOffer.Create(existingCardCount: 1);

            Assert.AreEqual(CardId.FastReload, offer.GetChoice(0));
            Assert.AreEqual(CardId.LongShield, offer.GetChoice(1));
            Assert.AreEqual(CardId.ShieldCoolant, offer.GetChoice(2));
        }

        [Test]
        public void ChoicePromptShowsNumberedCardsForHud()
        {
            CardDraftOffer offer = CardDraftOffer.Create(existingCardCount: 0);

            Assert.AreEqual("1 バースト / 2 クイックリロード / 3 パワーシールド", offer.FormatChoices());
        }

        [Test]
        public void CardTextUsesShortReadableNamesAndEffects()
        {
            Assert.AreEqual("バースト", CardText.Name(CardId.BurstShot));
            Assert.AreEqual("burst +2, mag +3, damage -60%, reload +0.25s", CardText.Effect(CardId.BurstShot));
            Assert.AreEqual("バースト - burst +2, mag +3, damage -60%, reload +0.25s", CardText.NameWithEffect(CardId.BurstShot));
            Assert.AreEqual("クイックリロード - reload -70%", CardText.NameWithEffect(CardId.FastReload));
        }
    }
}
