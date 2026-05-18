using Rounds2.Cards;
using System.Collections.Generic;

namespace Rounds2.UI
{
    public static class CardHudText
    {
        public static string FormatMatchCards(IReadOnlyList<CardId> leftCards, IReadOnlyList<CardId> rightCards)
        {
            return $"{FormatPlayerCards(1, leftCards)}\n\n{FormatPlayerCards(2, rightCards)}";
        }

        public static string FormatPlayerCards(int playerNumber, IReadOnlyList<CardId> cards)
        {
            if (cards == null || cards.Count == 0)
            {
                return $"P{playerNumber} CARDS\nNo cards";
            }

            List<CardId> orderedCards = new();
            Dictionary<CardId, int> counts = new();
            for (int i = 0; i < cards.Count; i++)
            {
                CardId card = cards[i];
                if (!counts.ContainsKey(card))
                {
                    counts[card] = 0;
                    orderedCards.Add(card);
                }

                counts[card]++;
            }

            string text = $"P{playerNumber} CARDS";
            foreach (CardId card in orderedCards)
            {
                CardDefinition definition = CardCatalog.Get(card);
                text += $"\n[{CardCategoryStyle.Label(definition.Category)}] {definition.Name} x{counts[card]}";
            }

            return text;
        }
    }
}
