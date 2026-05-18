using NUnit.Framework;
using Rounds2.Cards;
using Rounds2.UI;
using System;
using System.IO;
using UnityEngine;

namespace Rounds2.Tests.EditMode
{
    public sealed class DraftHudTextTests
    {
        [Test]
        public void FormatChoiceOfferShowsThreeNumberedCards()
        {
            CardDraftOffer offer = CardDraftOffer.Create(existingCardCount: 0);

            string text = DraftHudText.FormatChoiceOffer(playerNumber: 1, offer);

            StringAssert.Contains("P1 CARD PICK", text);
            StringAssert.Contains("[1] バースト - burst +2, mag +3, damage -60%, reload +0.25s", text);
            StringAssert.Contains("[2] クイックリロード - reload -70%", text);
            StringAssert.Contains("[3] パワーシールド - shield +0.2s, cooldown +0.25s", text);
            Assert.IsFalse(text.Contains("Extra Ammo"));
        }

        [Test]
        public void FormatChoiceOfferShowsCategoryStackingAndOwnedState()
        {
            CardDraftOffer offer = CardDraftOffer.Create(existingCardCount: 7);
            CardId[] ownedCards =
            {
                CardId.GlassCannon,
                CardId.BurstShot,
                CardId.BurstShot
            };

            string text = DraftHudText.FormatChoiceOffer(playerNumber: 1, offer, ownedCards);

            StringAssert.Contains("[1] グラスキャノン - damage +100%, hp x0.5, reload +0.25s | Projectile | Stack | Owned x1", text);
            StringAssert.Contains("[2] バウンシー - bounce +2, damage +25%, reload +0.25s | Projectile | Stack | New", text);
            StringAssert.Contains("[3] 巨大 - max hp +80 | Defense | Stack | New", text);
        }

        [Test]
        public void FormatRewardShowsAcquiredCardAsSingleCard()
        {
            CardId[] ownedCards =
            {
                CardId.BurstShot,
                CardId.BurstShot,
                CardId.BurstShot
            };

            string text = DraftHudText.FormatReward(playerNumber: 1, CardId.BurstShot, ownedCards);

            StringAssert.Contains("P1 CARD GET", text);
            StringAssert.Contains("バースト - burst +2, mag +3, damage -60%, reload +0.25s | ShotCount | Stack | Owned x3", text);
            Assert.AreEqual(2, text.Split('\n').Length);
        }

        [Test]
        public void DraftHudBuildsThreeCardPanelsForChoices()
        {
            string sourcePath = Path.Combine(Application.dataPath, "Scripts", "UI", "DraftHud.cs");
            string source = File.ReadAllText(sourcePath);

            Assert.IsTrue(source.Contains("DraftCardPanel", StringComparison.Ordinal));
            Assert.IsTrue(source.Contains("CreateCardPanel", StringComparison.Ordinal));
            Assert.IsTrue(source.Contains("HorizontalLayoutGroup", StringComparison.Ordinal));
            Assert.IsTrue(source.Contains("private readonly Text[] cardTexts", StringComparison.Ordinal));
            Assert.IsTrue(source.Contains("ApplyCardText", StringComparison.Ordinal));
        }

        [Test]
        public void DraftHudCardPanelsSubmitChoicesByClick()
        {
            string hudPath = Path.Combine(Application.dataPath, "Scripts", "UI", "DraftHud.cs");
            string controllerPath = Path.Combine(Application.dataPath, "Scripts", "Player", "PlayerController.cs");
            string hudSource = File.ReadAllText(hudPath);
            string controllerSource = File.ReadAllText(controllerPath);

            Assert.IsTrue(hudSource.Contains("public static event Action<int> ChoiceClicked", StringComparison.Ordinal));
            Assert.IsTrue(hudSource.Contains("Button button = panelObject.AddComponent<Button>()", StringComparison.Ordinal));
            Assert.IsTrue(hudSource.Contains("ChoiceClicked?.Invoke(choiceIndex)", StringComparison.Ordinal));
            Assert.IsTrue(controllerSource.Contains("DraftHud.ChoiceClicked += SubmitDraftChoice", StringComparison.Ordinal));
            Assert.IsTrue(controllerSource.Contains("DraftHud.ChoiceClicked -= SubmitDraftChoice", StringComparison.Ordinal));
        }

        [Test]
        public void SetManagerShowsRewardCardUntilRoundReset()
        {
            string sourcePath = Path.Combine(Application.dataPath, "Scripts", "Match", "SetManager.cs");
            string source = File.ReadAllText(sourcePath);

            Assert.IsTrue(source.Contains("rewardHudText", StringComparison.Ordinal));
            Assert.IsTrue(source.Contains("DraftHudText.FormatReward", StringComparison.Ordinal));
            Assert.IsTrue(source.Contains("rewardHudText = string.Empty", StringComparison.Ordinal));
            Assert.IsTrue(source.Contains(": rewardHudText", StringComparison.Ordinal));
        }

        [Test]
        public void CardHudTextSummarizesOwnedCardsByPlayer()
        {
            string text = CardHudText.FormatPlayerCards(
                playerNumber: 1,
                new[]
                {
                    CardId.BurstShot,
                    CardId.BurstShot,
                    CardId.FastReload
                });

            Assert.AreEqual("P1 CARDS\n[SHOT] バースト x2\n[RELOAD] クイックリロード x1", text);
        }

        [Test]
        public void CardHudTextShowsEmptyState()
        {
            string text = CardHudText.FormatPlayerCards(playerNumber: 2, Array.Empty<CardId>());

            Assert.AreEqual("P2 CARDS\nNo cards", text);
        }

        [Test]
        public void DraftHudUsesCategoryStyleForCardPanels()
        {
            string sourcePath = Path.Combine(Application.dataPath, "Scripts", "UI", "DraftHud.cs");
            string source = File.ReadAllText(sourcePath);

            Assert.IsTrue(source.Contains("CardCategoryStyle.ColorFor", StringComparison.Ordinal));
            Assert.IsTrue(source.Contains("SetCardCategory", StringComparison.Ordinal));
        }

        [Test]
        public void SetManagerSyncsOwnedCardHud()
        {
            string sourcePath = Path.Combine(Application.dataPath, "Scripts", "Match", "SetManager.cs");
            string source = File.ReadAllText(sourcePath);

            Assert.IsTrue(source.Contains("SetCardHudObserversRpc", StringComparison.Ordinal));
            Assert.IsTrue(source.Contains("CardHudText.FormatMatchCards", StringComparison.Ordinal));
            Assert.IsTrue(source.Contains("UpdateCardHud()", StringComparison.Ordinal));
        }
    }
}
