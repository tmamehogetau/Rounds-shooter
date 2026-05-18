using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Rounds2.UI
{
    public sealed class CardHud : MonoBehaviour
    {
        private static readonly List<CardHud> Instances = new();
        private static bool creatingRuntimeHud;
        private static string currentText = string.Empty;

        [SerializeField] private Text cardText;

        private void OnEnable()
        {
            if (!Instances.Contains(this))
            {
                Instances.Add(this);
            }

            ApplyCurrentText();
        }

        private void OnDisable()
        {
            Instances.Remove(this);
        }

        public static void SetCardText(string text)
        {
            currentText = text;
            EnsureRuntimeInstance();
            foreach (CardHud hud in Instances)
            {
                hud.ApplyCurrentText();
            }
        }

        private static void EnsureRuntimeInstance()
        {
            if (Instances.Count > 0 || creatingRuntimeHud || !Application.isPlaying || Application.isBatchMode)
            {
                return;
            }

            creatingRuntimeHud = true;
            GameObject canvasObject = new("CardHudRuntimeCanvas");
            Canvas canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObject.AddComponent<CanvasScaler>();

            GameObject textObject = new("CardHudText");
            textObject.transform.SetParent(canvasObject.transform, false);
            RectTransform textRect = textObject.AddComponent<RectTransform>();
            textRect.anchorMin = new Vector2(1f, 0.5f);
            textRect.anchorMax = new Vector2(1f, 0.5f);
            textRect.pivot = new Vector2(1f, 0.5f);
            textRect.anchoredPosition = new Vector2(-16f, 0f);
            textRect.sizeDelta = new Vector2(240f, 260f);

            CardHud hud = canvasObject.AddComponent<CardHud>();
            hud.cardText = textObject.AddComponent<Text>();
            hud.cardText.alignment = TextAnchor.UpperRight;
            hud.cardText.color = new Color(0.9f, 0.96f, 1f, 0.84f);
            hud.cardText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            hud.cardText.fontSize = 14;
            hud.cardText.fontStyle = FontStyle.Bold;
            hud.cardText.horizontalOverflow = HorizontalWrapMode.Wrap;
            hud.cardText.verticalOverflow = VerticalWrapMode.Truncate;
            creatingRuntimeHud = false;
            hud.ApplyCurrentText();
        }

        private void ApplyCurrentText()
        {
            if (cardText != null)
            {
                cardText.text = currentText;
            }
        }
    }
}
