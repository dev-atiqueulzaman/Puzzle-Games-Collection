using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Full-screen store with two tabs: Store (Remove Ads and coin packs) and Premium (subscriptions).
/// Built in code so any scene can open it with StorePanel.Show(). Back closes it.
/// </summary>
public static class StorePanel
{
    public enum Tab { Store, Premium }

    private static readonly Color Dim = new Color(0f, 0f, 0f, 0.75f);
    private static readonly Color PanelColor = new Color(0.13f, 0.15f, 0.25f, 1f);
    private static readonly Color CardColor = new Color(0.2f, 0.23f, 0.36f, 1f);
    private static readonly Color Green = new Color(0.2f, 0.7f, 0.35f);
    private static readonly Color Gold = new Color(1f, 0.72f, 0.15f);
    private static readonly Color Grey = new Color(0.4f, 0.43f, 0.55f);

    private static GameObject root;
    private static RectTransform content;
    private static TextMeshProUGUI toast;
    private static Tab current;
    private static Button storeTab;
    private static Button premiumTab;

    public static bool IsOpen => root != null;

    public static void Show(Tab tab = Tab.Store)
    {
        HubStore.Connect();
        if (root != null) Close();

        current = tab;
        Build();
        Refresh();

        HubStore.Changed += Refresh;
        HubStore.Message += ShowToast;
        FirebaseManager.LogEvent("store_open_" + tab.ToString().ToLower());
    }

    /// <summary>Opens the coin packs with a short message, for the moment a player cannot afford something.</summary>
    public static void ShowNotEnoughCoins()
    {
        Show(Tab.Store);
        ShowToast("Not enough coins. Get more here!");
        FirebaseManager.LogEvent("store_open_not_enough_coins");
    }

    public static void Close()
    {
        if (root == null) return;
        HubStore.Changed -= Refresh;
        HubStore.Message -= ShowToast;
        Object.Destroy(root);
        root = null;
    }

    private static void Build()
    {
        root = new GameObject("StorePanel", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Object.DontDestroyOnLoad(root);
        var canvas = root.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 30000;
        var scaler = root.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080, 2400);
        scaler.matchWidthOrHeight = 0.5f;

        var dim = Img(root.transform, Dim);
        Stretch(dim.rectTransform);
        // Tapping outside the panel closes it
        dim.gameObject.AddComponent<Button>().onClick.AddListener(Close);

        var panel = Img(root.transform, PanelColor);
        Place(panel.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(980, 1620));
        panel.raycastTarget = true;
        panel.rectTransform.localScale = Vector3.one * 0.9f;
        panel.rectTransform.DOScale(1f, 0.2f).SetEase(Ease.OutBack).SetUpdate(true).SetLink(panel.gameObject);

        Text(panel.transform, "Store", new Vector2(0.5f, 1f), new Vector2(0, -80), new Vector2(600, 110), 70, Color.white);
        Btn(panel.transform, "X", new Vector2(1f, 1f), new Vector2(-70, -70), new Vector2(100, 100), Grey, 56, Close);

        storeTab = Btn(panel.transform, "Coins & Ads", new Vector2(0.5f, 1f), new Vector2(-230, -200), new Vector2(430, 110), Grey, 44, () => Switch(Tab.Store));
        premiumTab = Btn(panel.transform, "Premium", new Vector2(0.5f, 1f), new Vector2(230, -200), new Vector2(430, 110), Grey, 44, () => Switch(Tab.Premium));

        var area = new GameObject("Content", typeof(RectTransform));
        area.transform.SetParent(panel.transform, false);
        content = area.GetComponent<RectTransform>();
        content.anchorMin = new Vector2(0f, 0f);
        content.anchorMax = new Vector2(1f, 1f);
        content.offsetMin = new Vector2(40, 40);
        content.offsetMax = new Vector2(-40, -280);

        toast = Text(panel.transform, "", new Vector2(0.5f, 0f), new Vector2(0, 110), new Vector2(880, 90), 40, Gold);
        toast.raycastTarget = false;
    }

    private static void Switch(Tab tab)
    {
        current = tab;
        Refresh();
    }

    private static void ShowToast(string message)
    {
        if (toast == null) return;
        toast.text = message;
        toast.DOKill();
        toast.alpha = 1f;
        toast.DOFade(0f, 0.6f).SetDelay(2.5f).SetUpdate(true).SetLink(toast.gameObject);
    }

    private static void Refresh()
    {
        if (root == null) return;

        storeTab.GetComponent<Image>().color = current == Tab.Store ? Green : Grey;
        premiumTab.GetComponent<Image>().color = current == Tab.Premium ? Gold : Grey;

        for (int i = content.childCount - 1; i >= 0; i--)
            Object.Destroy(content.GetChild(i).gameObject);

        float y = 0f;
        if (current == Tab.Store) BuildStore(ref y);
        else BuildPremium(ref y);
    }

    private static void BuildStore(ref float y)
    {
        if (!HubStore.OwnsNoAds)
            Card(ref y, "Remove Ads", "No banner or pop-up ads", HubStore.PriceOf(HubStore.NoAdsId), Gold, () => HubStore.Buy(HubStore.NoAdsId));
        else
            Card(ref y, "Ads removed", "Thank you for your support", "Owned", Grey, null);

        Pack(ref y, HubStore.Coins1kId, "1,000 Coins", "Starter pack");
        Pack(ref y, HubStore.Coins5kId, "5,000 Coins", "Most popular");
        Pack(ref y, HubStore.Coins10kId, "10,000 Coins", "Best value");

        Btn(content, "Restore Purchases", new Vector2(0.5f, 1f), new Vector2(0, y - 70), new Vector2(560, 100), Grey, 40, HubStore.Restore);
    }

    private static void BuildPremium(ref float y)
    {
        var title = Text(content, HubStore.IsSubscribed ? "Premium is active" : "Go Premium", new Vector2(0.5f, 1f), new Vector2(0, y - 60), new Vector2(880, 100), 60, Gold);
        title.fontStyle = FontStyles.Bold;
        y -= 120;
        Text(content, "No ads in every game\nSupport new puzzle games", new Vector2(0.5f, 1f), new Vector2(0, y - 80), new Vector2(880, 180), 44, Color.white);
        y -= 200;

        Plan(ref y, HubStore.SubWeeklyId, "Weekly", "Billed every week", false);
        Plan(ref y, HubStore.SubMonthlyId, "Monthly", "Billed every month", false);
        Plan(ref y, HubStore.SubYearlyId, "Yearly", "Best value", true);

        Text(content, "Renews automatically until cancelled in Google Play. Cancel any time.", new Vector2(0.5f, 1f), new Vector2(0, y - 50), new Vector2(880, 110), 32, new Color(0.75f, 0.78f, 0.88f));
        Btn(content, "Restore Purchases", new Vector2(0.5f, 1f), new Vector2(0, y - 180), new Vector2(560, 100), Grey, 40, HubStore.Restore);
    }

    private static void Pack(ref float y, string id, string title, string subtitle)
    {
        Card(ref y, title, subtitle, HubStore.PriceOf(id), Green, () => HubStore.Buy(id));
    }

    private static void Plan(ref float y, string id, string title, string subtitle, bool best)
    {
        Card(ref y, title, subtitle, HubStore.PriceOf(id), best ? Gold : Green, () => HubStore.Buy(id), best);
    }

    // One row: title and subtitle on the left, buy button on the right
    private static void Card(ref float y, string title, string subtitle, string price, Color buttonColor, System.Action onBuy, bool highlight = false)
    {
        const float height = 190f;
        var card = Img(content, highlight ? new Color(0.32f, 0.27f, 0.1f, 1f) : CardColor);
        Place(card.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, y - height / 2f), new Vector2(900, height));

        var t = Text(card.transform, title, new Vector2(0f, 0.5f), new Vector2(40 + 260, 32), new Vector2(520, 80), 52, Color.white);
        t.alignment = TextAlignmentOptions.Left;
        t.fontStyle = FontStyles.Bold;
        var s = Text(card.transform, subtitle, new Vector2(0f, 0.5f), new Vector2(40 + 260, -36), new Vector2(520, 60), 34, new Color(0.75f, 0.78f, 0.88f));
        s.alignment = TextAlignmentOptions.Left;

        string label = string.IsNullOrEmpty(price) ? "..." : price;
        var button = Btn(card.transform, label, new Vector2(1f, 0.5f), new Vector2(-190, 0), new Vector2(320, 120), buttonColor, 46, onBuy);
        button.interactable = onBuy != null && !string.IsNullOrEmpty(price);

        y -= height + 24f;
    }

    private static Image Img(Transform parent, Color color)
    {
        var image = new GameObject("Image", typeof(Image)).GetComponent<Image>();
        image.transform.SetParent(parent, false);
        image.color = color;
        return image;
    }

    private static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
    }

    private static void Place(RectTransform rect, Vector2 anchor, Vector2 position, Vector2 size)
    {
        rect.anchorMin = rect.anchorMax = anchor;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
    }

    private static TextMeshProUGUI Text(Transform parent, string value, Vector2 anchor, Vector2 position, Vector2 size, float fontSize, Color color)
    {
        var text = new GameObject("Text", typeof(TextMeshProUGUI)).GetComponent<TextMeshProUGUI>();
        text.transform.SetParent(parent, false);
        Place(text.rectTransform, anchor, position, size);
        text.text = value;
        text.fontSize = fontSize;
        text.color = color;
        text.alignment = TextAlignmentOptions.Center;
        text.raycastTarget = false;
        return text;
    }

    private static Button Btn(Transform parent, string label, Vector2 anchor, Vector2 position, Vector2 size, Color color, float fontSize, System.Action onClick)
    {
        var image = Img(parent, color);
        Place(image.rectTransform, anchor, position, size);
        var button = image.gameObject.AddComponent<Button>();
        if (onClick != null) button.onClick.AddListener(() => onClick());
        Text(image.transform, label, new Vector2(0.5f, 0.5f), Vector2.zero, size, fontSize, Color.white);
        return button;
    }
}
