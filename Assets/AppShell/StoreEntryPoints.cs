using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Hub entry points to the store: the coin pill opens the Store tab (with a + badge)
/// and a crown button opens the subscription tab. The crown is hidden for subscribers.
/// </summary>
public class StoreEntryPoints : MonoBehaviour
{
    [SerializeField] private RectTransform coinPill;
    [SerializeField] private Vector2 premiumPosition = new Vector2(222f, -150f);

    private GameObject premiumButton;
    private GameObject saleTag;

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
        if (coinPill != null) saleTag = CreateSaleTag(coinPill);
        HubStore.ClaimDailyDrip();
        HubStore.Changed += Refresh;
        Refresh();

        // Give the store a moment to return prices before deciding on an offer
        Invoke(nameof(ShowDueOffer), 2f);
    }

    private void ShowDueOffer() => OfferManager.OnHubShown();

    private void OnDestroy()
    {
        HubStore.Changed -= Refresh;
    }

    private void Refresh()
    {
        // Stays visible for subscribers as their Premium badge; it opens the "Premium is active" tab
        if (premiumButton != null) premiumButton.SetActive(true);
        if (saleTag != null) saleTag.SetActive(OfferManager.StarterAvailable);
    }

    // Small "STARTER DEAL" tag under the coin pill that opens the Deals tab
    private static GameObject CreateSaleTag(RectTransform pill)
    {
        var skin = StoreSkin.Get();
        var image = Round(pill, "SaleTag", 44f, skin);
        image.color = StoreSkin.Blue;
        image.gameObject.AddComponent<Button>().onClick.AddListener(() => StorePanel.Show(StorePanel.Tab.Deals));
        var rect = image.rectTransform;
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = new Vector2(0f, -4f);
        rect.sizeDelta = new Vector2(200f, 44f);
        image.pixelsPerUnitMultiplier = 140f / 44f;

        var text = new GameObject("Label", typeof(TextMeshProUGUI)).GetComponent<TextMeshProUGUI>();
        text.transform.SetParent(rect, false);
        if (skin != null && skin.titleFont != null) text.font = skin.titleFont;
        text.text = "STARTER DEAL";
        text.fontSize = 26;
        text.color = Color.white;
        text.alignment = TextAlignmentOptions.Center;
        text.raycastTarget = false;
        var textRect = text.rectTransform;
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = textRect.offsetMax = Vector2.zero;
        return image.gameObject;
    }

    // A round orange button: the hub's pill artwork with corners as large as half the size
    private static Image Round(Transform parent, string name, float size, StoreSkin skin)
    {
        var image = new GameObject(name, typeof(Image)).GetComponent<Image>();
        image.transform.SetParent(parent, false);
        image.color = StoreSkin.Orange;
        if (skin != null && skin.button != null)
        {
            image.sprite = StoreSkin.Sliced(skin.button, 70f);
            image.type = Image.Type.Sliced;
            image.pixelsPerUnitMultiplier = 140f / size;
        }
        image.rectTransform.sizeDelta = new Vector2(size, size);
        return image;
    }

    private static void AddPlusBadge(RectTransform pill)
    {
        var skin = StoreSkin.Get();
        var badge = Round(pill, "PlusBadge", 66f, skin);
        badge.raycastTarget = false;
        var rect = badge.rectTransform;
        rect.anchorMin = rect.anchorMax = new Vector2(0f, 0.5f);
        rect.anchoredPosition = new Vector2(-34f, 0f);

        var text = new GameObject("Plus", typeof(TextMeshProUGUI)).GetComponent<TextMeshProUGUI>();
        text.transform.SetParent(rect, false);
        if (skin != null && skin.titleFont != null) text.font = skin.titleFont;
        text.text = "+";
        text.fontSize = 54;
        text.color = Color.white;
        text.alignment = TextAlignmentOptions.Center;
        text.raycastTarget = false;
        var textRect = text.rectTransform;
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = textRect.offsetMax = Vector2.zero;
    }

    private GameObject CreatePremiumButton()
    {
        var skin = StoreSkin.Get();
        var image = Round(transform, "PremiumButton", 110f, skin);
        image.gameObject.AddComponent<Button>().onClick.AddListener(() => StorePanel.Show(StorePanel.Tab.Premium));

        // Top-left, in the gap between Settings and the title
        var rect = image.rectTransform;
        rect.anchorMin = rect.anchorMax = new Vector2(0f, 1f);
        rect.pivot = new Vector2(0f, 0.5f);
        rect.anchoredPosition = premiumPosition;

        if (skin != null && skin.crown != null)
        {
            var crown = new GameObject("Crown", typeof(Image)).GetComponent<Image>();
            crown.transform.SetParent(rect, false);
            crown.sprite = skin.crown;
            crown.preserveAspect = true;
            crown.raycastTarget = false;
            var crownRect = crown.rectTransform;
            crownRect.anchorMin = crownRect.anchorMax = new Vector2(0.5f, 0.5f);
            crownRect.anchoredPosition = Vector2.zero;
            crownRect.sizeDelta = new Vector2(72f, 60f);
        }
        return image.gameObject;
    }
}
