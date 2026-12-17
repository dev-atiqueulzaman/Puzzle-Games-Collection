using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Hub entry points to the store: the coin pill opens the Store tab (with a + badge)
/// and a Premium button opens the subscription tab. Both are hidden once ads are gone.
/// </summary>
public class StoreEntryPoints : MonoBehaviour
{
    [SerializeField] private RectTransform coinPill;
    [SerializeField] private Vector2 premiumPosition = new Vector2(222f, -150f);

    private GameObject premiumButton;

    private void Start()
    {
        if (coinPill != null)
        {
            var button = coinPill.gameObject.GetComponent<Button>();
            if (button == null) button = coinPill.gameObject.AddComponent<Button>();
            button.onClick.AddListener(() => StorePanel.Show(StorePanel.Tab.Store));
            AddPlusBadge(coinPill);
        }

        premiumButton = CreatePremiumButton();
        HubStore.Changed += Refresh;
        Refresh();
    }

    private void OnDestroy()
    {
        HubStore.Changed -= Refresh;
    }

    private void Refresh()
    {
        if (premiumButton != null) premiumButton.SetActive(!HubStore.IsSubscribed);
    }

    private static void AddPlusBadge(RectTransform pill)
    {
        var badge = new GameObject("PlusBadge", typeof(Image)).GetComponent<Image>();
        badge.transform.SetParent(pill, false);
        badge.color = new Color(0.2f, 0.7f, 0.35f, 1f);
        badge.raycastTarget = false;
        var rect = badge.rectTransform;
        rect.anchorMin = rect.anchorMax = new Vector2(0f, 0.5f);
        rect.anchoredPosition = new Vector2(-34f, 0f);
        rect.sizeDelta = new Vector2(66f, 66f);

        var text = new GameObject("Plus", typeof(TextMeshProUGUI)).GetComponent<TextMeshProUGUI>();
        text.transform.SetParent(rect, false);
        text.text = "+";
        text.fontSize = 60;
        text.fontStyle = FontStyles.Bold;
        text.alignment = TextAlignmentOptions.Center;
        text.raycastTarget = false;
        var textRect = text.rectTransform;
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = textRect.offsetMax = Vector2.zero;
    }

    private GameObject CreatePremiumButton()
    {
        var image = new GameObject("PremiumButton", typeof(Image), typeof(Button)).GetComponent<Image>();
        image.transform.SetParent(transform, false);
        image.color = new Color(1f, 0.72f, 0.15f, 1f);
        var rect = image.rectTransform;
        // Top-left, in the gap between Settings and the title
        rect.anchorMin = rect.anchorMax = new Vector2(0f, 1f);
        rect.pivot = new Vector2(0f, 0.5f);
        rect.anchoredPosition = premiumPosition;
        rect.sizeDelta = new Vector2(170f, 70f);
        image.GetComponent<Button>().onClick.AddListener(() => StorePanel.Show(StorePanel.Tab.Premium));

        var text = new GameObject("Label", typeof(TextMeshProUGUI)).GetComponent<TextMeshProUGUI>();
        text.transform.SetParent(rect, false);
        text.text = "Premium";
        text.fontSize = 32;
        text.fontStyle = FontStyles.Bold;
        text.color = new Color(0.25f, 0.15f, 0f, 1f);
        text.alignment = TextAlignmentOptions.Center;
        text.raycastTarget = false;
        var textRect = text.rectTransform;
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = textRect.offsetMax = Vector2.zero;
        return image.gameObject;
    }
}
