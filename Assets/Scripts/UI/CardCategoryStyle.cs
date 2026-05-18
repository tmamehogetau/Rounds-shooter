using Rounds2.Cards;
using UnityEngine;

namespace Rounds2.UI
{
    public static class CardCategoryStyle
    {
        public static string Label(CardCategory category)
        {
            return category switch
            {
                CardCategory.ShotCount => "SHOT",
                CardCategory.Reload => "RELOAD",
                CardCategory.Defense => "DEFENSE",
                CardCategory.Projectile => "PROJECTILE",
                _ => "CARD"
            };
        }

        public static Color ColorFor(CardCategory category)
        {
            return category switch
            {
                CardCategory.ShotCount => new Color(0.52f, 0.14f, 0.14f, 0.9f),
                CardCategory.Reload => new Color(0.12f, 0.38f, 0.24f, 0.9f),
                CardCategory.Defense => new Color(0.12f, 0.24f, 0.48f, 0.9f),
                CardCategory.Projectile => new Color(0.48f, 0.38f, 0.12f, 0.9f),
                _ => new Color(0.07f, 0.08f, 0.1f, 0.9f)
            };
        }
    }
}
