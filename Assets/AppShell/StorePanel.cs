using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Store popup in the hub's Settings style: light rounded panel, blue titles, orange pill buttons.
/// Two tabs: Store (Remove Ads and coin packs) and Premium (subscriptions).
/// Built in code so any scene can open it with StorePanel.Show(). Back closes it.
/// </summary>
public static class StorePanel
{
    public enum Tab { Store, Deals, Premium }

    private static readonly Color Dim = new Color(0f, 0f, 0f, 0.7f);
    private static readonly Color Dark = new Color32(0x3E, 0x4F, 0xB5, 255);

    private static GameObject root;
    private static RectTransform panel;
    private static RectTransform content;
    private static TextMeshProUGUI toast;
    private static Tab current;
    private static Button storeTab;
    private static Button dealsTab;
    private static Button premiumTab;
    private static StoreSkin skin;
    // Set while the Get More popup is showing; null otherwise
    private static BoosterWallet.Type? getMoreType;
    private static System.Action getMoreGranted;

    public static bool IsOpen => root != null;

    /// <summary>
    /// Small popup for a player who needs a booster and has none:
    /// watch an ad, spend coins, or open the pack deals.
    /// </summary>
    public static void ShowGetMore(BoosterWallet.Type type, System.Action onGranted = null)
    {
        Show(Tab.Deals);
        getMoreType = type;
        getMoreGranted = onGranted;
        Refresh();
        FirebaseManager.LogEvent("get_more_" + type.ToString().ToLower());
    }

    public static void Show(Tab tab = Tab.Store)
    {
        HubStore.Connect();
        if (root != null) Close();

        getMoreType = null;
        getMoreGranted = null;
        skin = StoreSkin.Get();
        current = tab;
        Build();
        Refresh();
        PanelFx.PlayOpen();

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
        var closing = root;
        root = null;
        PanelFx.PlayClose();
        // Shrink and fade out, then remove
        var raycaster = closing.GetComponent<GraphicRaycaster>();
        if (raycaster != null) raycaster.enabled = false;
        var fade = closing.AddComponent<CanvasGroup>();
        fade.DOFade(0f, 0.18f).SetUpdate(true).SetLink(closing);
        if (panel != null) panel.DOScale(0.88f, 0.18f).SetEase(Ease.InBack).SetUpdate(true).SetLink(closing);
        Object.Destroy(closing, 0.2f);
    }

    private static void Build()
    {
        root = new GameObject("StorePanel", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster), typeof(NoPanelFx));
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
        // Tapping outside the popup closes it
        dim.gameObject.AddComponent<Button>().onClick.AddListener(Close);

        var bg = Img(parent: root.transform, sprite: skin != null ? StoreSkin.Sliced(skin.panel, 110f) : null, color: Color.white, multiplier: 1.2f);
        panel = bg.rectTransform;
        Place(panel, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(940, 1500));
        panel.localScale = Vector3.one * 0.9f;
        panel.DOScale(1f, 0.2f).SetEase(Ease.OutBack).SetUpdate(true).SetLink(bg.gameObject);

        var title = Label(panel, "Store", new Vector2(0.5f, 1f), new Vector2(0, -100), new Vector2(600, 110), 84, StoreSkin.Blue, Font.Title);
        title.name = "Title";

        var closeImage = Img(panel, Color.white);
        if (skin != null) closeImage.sprite = skin.close;
        closeImage.preserveAspect = true;
        Place(closeImage.rectTransform, new Vector2(1f, 1f), new Vector2(-85, -90), new Vector2(64, 64));
        var close = closeImage.gameObject.AddComponent<Button>();
        close.onClick.AddListener(Close);
        // A larger invisible target so the small X is easy to hit
        var hit = Img(closeImage.transform, new Color(1, 1, 1, 0));
        Place(hit.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(150, 150));

        storeTab = Pill(panel, "Coins", new Vector2(0.5f, 1f), new Vector2(-290, -235), new Vector2(270, 100), StoreSkin.Orange, 44, () => Switch(Tab.Store));
        dealsTab = Pill(panel, "Deals", new Vector2(0.5f, 1f), new Vector2(0, -235), new Vector2(270, 100), StoreSkin.Lavender, 44, () => Switch(Tab.Deals));
        premiumTab = Pill(panel, "Premium", new Vector2(0.5f, 1f), new Vector2(290, -235), new Vector2(270, 100), StoreSkin.Lavender, 44, () => Switch(Tab.Premium));

        var area = new GameObject("Content", typeof(RectTransform));
        area.transform.SetParent(panel, false);
        content = area.GetComponent<RectTransform>();
        content.anchorMin = Vector2.zero;
        content.anchorMax = Vector2.one;
        content.offsetMin = new Vector2(40, 40);
        content.offsetMax = new Vector2(-40, -320);

        toast = Label(panel, "", new Vector2(0.5f, 0f), new Vector2(0, -60), new Vector2(880, 80), 40, StoreSkin.Orange, Font.Button);
        toast.raycastTarget = false;
    }

    private static void Switch(Tab tab)
    {
        current = tab;
        getMoreType = null;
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

        SetTab(storeTab, current == Tab.Store);
        SetTab(dealsTab, current == Tab.Deals);
        SetTab(premiumTab, current == Tab.Premium);

        for (int i = content.childCount - 1; i >= 0; i--)
            Object.Destroy(content.GetChild(i).gameObject);

        float y = 0f;
        if (current == Tab.Store)
        {
            panel.sizeDelta = new Vector2(940, 1560);
            BuildStore(ref y);
        }
        else if (current == Tab.Deals)
        {
            panel.sizeDelta = new Vector2(940, getMoreType.HasValue ? 1640 : 1500);
            BuildDeals(ref y);
        }
        else
        {
            panel.sizeDelta = new Vector2(940, 1750);
            BuildPremium(ref y);
        }
    }

    private static void SetTab(Button tab, bool selected)
    {
        tab.GetComponent<Image>().color = selected ? StoreSkin.Orange : StoreSkin.Lavender;
        tab.GetComponentInChildren<TextMeshProUGUI>().color = selected ? Color.white : StoreSkin.Blue;
    }

    private static void BuildStore(ref float y)
    {
        var coin = skin != null ? skin.coin : null;
        Row(ref y, coin, "1,000 Coins", "Small pouch", HubStore.PriceOf(HubStore.Coins1kId), false, () => HubStore.Buy(HubStore.Coins1kId), 80);
        Row(ref y, coin, "5,000 Coins", "Most popular", HubStore.PriceOf(HubStore.Coins5kId), false, () => HubStore.Buy(HubStore.Coins5kId), 92);
        Row(ref y, coin, "10,000 Coins", "Great value", HubStore.PriceOf(HubStore.Coins10kId), false, () => HubStore.Buy(HubStore.Coins10kId), 104);
        Row(ref y, coin, "25,000 Coins", "Big stash", HubStore.PriceOf(HubStore.Coins25kId), false, () => HubStore.Buy(HubStore.Coins25kId), 116);
        Row(ref y, coin, "60,000 Coins", "Best value", HubStore.PriceOf(HubStore.Coins60kId), true, () => HubStore.Buy(HubStore.Coins60kId), 128);

        RestoreLink(y - 10);
    }

    private static void BuildDeals(ref float y)
    {
        if (getMoreType.HasValue) BuildGetMore(ref y);

        if (!HubStore.StarterPackBought)
            Row(ref y, skin != null ? skin.coin : null, "Starter Pack", HubStore.StarterCoins.ToString("N0") + " coins + boosters",
                HubStore.PriceOf(HubStore.StarterPackId), true, () => HubStore.Buy(HubStore.StarterPackId), 100);

        Row(ref y, null, "Boosters", HubStore.SmallBoosters + " of every booster", HubStore.PriceOf(HubStore.BoostersSmallId), false, () => HubStore.Buy(HubStore.BoostersSmallId));
        Row(ref y, null, "Mega Boosters", HubStore.LargeBoosters + " of every booster", HubStore.PriceOf(HubStore.BoostersLargeId), false, () => HubStore.Buy(HubStore.BoostersLargeId));

        if (!HubStore.OwnsNoAds)
            Row(ref y, null, "No Ads + Coins", "Plus " + HubStore.NoAdsPlusCoins.ToString("N0") + " coins", HubStore.PriceOf(HubStore.NoAdsPlusId), false, () => HubStore.Buy(HubStore.NoAdsPlusId));
        else
            Row(ref y, null, "Ads removed", "Thank you for your support", "Owned", false, null);

        RestoreLink(y - 10);
    }

    // Shown at the top of Deals when a game asked for a booster the player has run out of
    private static void BuildGetMore(ref float y)
    {
        var type = getMoreType.Value;
        Label(content, "Out of " + BoosterWallet.DisplayName(type) + "!", new Vector2(0.5f, 1f), new Vector2(0, y - 40), new Vector2(800, 80), 56, StoreSkin.Blue, Font.Title);
        y -= 80;

        const int adReward = 1;
        const int coinCost = 150;

        var ad = Pill(content, "Watch ad: +" + adReward, new Vector2(0.5f, 1f), new Vector2(-210, y - 60), new Vector2(410, 110), StoreSkin.Green, 40, () =>
        {
            if (AdsAdapter.isRewardedReady())
                AdsAdapter.showRewardedVideo(() => GrantMore(type, adReward));
            else
                ShowToast("No video ready, try again soon");
        });
        ad.interactable = true;

        Pill(content, "Use " + coinCost + " coins", new Vector2(0.5f, 1f), new Vector2(210, y - 60), new Vector2(410, 110), StoreSkin.Orange, 40, () =>
        {
            if (DataSaver.GetCoins() >= coinCost)
            {
                DataSaver.SpendCoins(coinCost);
                GrantMore(type, 1);
            }
            else
            {
                Switch(Tab.Store);
                ShowToast("Not enough coins. Get more here!");
            }
        });
        y -= 140;
    }

    private static void GrantMore(BoosterWallet.Type type, int amount)
    {
        BoosterWallet.Add(type, amount);
        var granted = getMoreGranted;
        Close();
        granted?.Invoke();
    }

    private static void BuildPremium(ref float y)
    {
        var crown = Img(content, Color.white);
        if (skin != null) crown.sprite = skin.crown;
        crown.preserveAspect = true;
        crown.raycastTarget = false;
        Place(crown.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, y - 100), new Vector2(210, 160));
        y -= 215;

        Label(content, HubStore.IsSubscribed ? "Premium is active" : "Go Premium", new Vector2(0.5f, 1f), new Vector2(0, y - 45), new Vector2(800, 90), 70, StoreSkin.Blue, Font.Title);
        y -= 100;
        Label(content, "No ads in every game\nFree boosters every day\nSupport new puzzle games", new Vector2(0.5f, 1f), new Vector2(0, y - 85), new Vector2(800, 180), 42, StoreSkin.Grey, Font.Body);
        y -= 220;

        Row(ref y, null, "Weekly", "Billed every week", HubStore.PriceOf(HubStore.SubWeeklyId), false, () => HubStore.Buy(HubStore.SubWeeklyId));
        Row(ref y, null, "Monthly", "Billed every month", HubStore.PriceOf(HubStore.SubMonthlyId), false, () => HubStore.Buy(HubStore.SubMonthlyId));
        Row(ref y, null, "Yearly", "Save the most", HubStore.PriceOf(HubStore.SubYearlyId), true, () => HubStore.Buy(HubStore.SubYearlyId));

        Label(content, "Renews automatically until cancelled in Google Play. Cancel any time.", new Vector2(0.5f, 1f), new Vector2(0, y - 50), new Vector2(800, 100), 32, StoreSkin.Grey, Font.Body);
        RestoreLink(y - 140);
    }

    // One card: optional icon, title and subtitle on the left, price button on the right
    private static void Row(ref float y, Sprite icon, string title, string subtitle, string price, bool best, System.Action onBuy, float iconSize = 100f)
    {
        const float height = 190f;
        var card = Img(parent: content, sprite: skin != null ? StoreSkin.Sliced(skin.card, 70f) : null, color: best ? StoreSkin.Peach : Color.white, multiplier: 1.2f);
        Place(card.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, y - height / 2f), new Vector2(860, height));

        float textX = 40f;
        if (icon != null)
        {
            var image = Img(card.transform, Color.white);
            image.sprite = icon;
            image.preserveAspect = true;
            image.raycastTarget = false;
            Place(image.rectTransform, new Vector2(0f, 0.5f), new Vector2(40 + 65, 0), new Vector2(iconSize, iconSize));
            textX = 40f + 140f;
        }

        var t = Label(card.transform, title, new Vector2(0f, 0.5f), new Vector2(textX + 200, 30), new Vector2(400, 80), 50, StoreSkin.Blue, Font.Title);
        t.alignment = TextAlignmentOptions.Left;
        var s = Label(card.transform, subtitle, new Vector2(0f, 0.5f), new Vector2(textX + 200, -38), new Vector2(400, 56), 32, StoreSkin.Grey, Font.Body);
        s.alignment = TextAlignmentOptions.Left;

        bool owned = onBuy == null;
        string label = string.IsNullOrEmpty(price) ? "..." : price;
        var button = Pill(card.transform, label, new Vector2(1f, 0.5f), new Vector2(-185, 0), new Vector2(310, 112), owned ? StoreSkin.Green : StoreSkin.Orange, 46, onBuy);
        button.interactable = !owned && !string.IsNullOrEmpty(price);

        if (best)
        {
            var tag = Pill(card.transform, "BEST VALUE", new Vector2(1f, 1f), new Vector2(-150, -10), new Vector2(240, 46), StoreSkin.Blue, 26, null);
            tag.transition = Selectable.Transition.None;
        }

        y -= height + 24f;
    }

    private static void RestoreLink(float y)
    {
        var link = Label(content, "Restore Purchases", new Vector2(0.5f, 1f), new Vector2(0, y - 40), new Vector2(560, 80), 42, StoreSkin.Blue, Font.Body);
        link.fontStyle = FontStyles.Underline;
        link.raycastTarget = true;
        link.gameObject.AddComponent<Button>().onClick.AddListener(HubStore.Restore);
    }

    private enum Font { Title, Button, Body }

    private static TMP_FontAsset FontFor(Font kind)
    {
        if (skin == null) return null;
        switch (kind)
        {
            case Font.Title: return skin.titleFont;
            case Font.Button: return skin.buttonFont;
            default: return skin.bodyFont;
        }
    }

    private static Image Img(Transform parent, Color color) => Img(parent, null, color, 1f);

    private static Image Img(Transform parent, Sprite sprite, Color color, float multiplier)
    {
        var image = new GameObject("Image", typeof(Image)).GetComponent<Image>();
        image.transform.SetParent(parent, false);
        image.color = color;
        if (sprite != null)
        {
            image.sprite = sprite;
            image.type = Image.Type.Sliced;
            image.pixelsPerUnitMultiplier = multiplier;
        }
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

    private static TextMeshProUGUI Label(Transform parent, string value, Vector2 anchor, Vector2 position, Vector2 size, float fontSize, Color color, Font kind)
    {
        var text = new GameObject("Text", typeof(TextMeshProUGUI)).GetComponent<TextMeshProUGUI>();
        text.transform.SetParent(parent, false);
        Place(text.rectTransform, anchor, position, size);
        var font = FontFor(kind);
        if (font != null) text.font = font;
        text.text = value;
        text.fontSize = fontSize;
        text.color = color;
        text.alignment = TextAlignmentOptions.Center;
        text.enableWordWrapping = true;
        text.raycastTarget = false;
        return text;
    }

    // Rounded pill button using the hub's orange button artwork
    private static Button Pill(Transform parent, string label, Vector2 anchor, Vector2 position, Vector2 size, Color color, float fontSize, System.Action onClick)
    {
        var image = Img(parent, skin != null ? StoreSkin.Sliced(skin.button, 70f) : null, color, Mathf.Max(1f, 140f / Mathf.Max(size.y, 1f)));
        Place(image.rectTransform, anchor, position, size);
        var button = image.gameObject.AddComponent<Button>();
        if (onClick != null) button.onClick.AddListener(() => onClick());
        var text = Label(image.transform, label, new Vector2(0.5f, 0.5f), Vector2.zero, size, fontSize, color == StoreSkin.Lavender ? StoreSkin.Blue : Color.white, Font.Title);
        text.enableAutoSizing = true;
        text.fontSizeMax = fontSize;
        text.fontSizeMin = fontSize * 0.5f;
        return button;
    }
}
