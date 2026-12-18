using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MultiTechStudio.EscapeGame
{
    public class FeatureManager : MonoBehaviour
    {
        private UiManager uiManager;

        [Header("Hint")]
        [SerializeField] private Button hintButton;
        [SerializeField] private TextMeshProUGUI hintCountText;

        [Header("Grid")]
        [SerializeField] private Button gridButton;
        [SerializeField] private TextMeshProUGUI gridCountText;

        [Header("Destroyer")]
        [SerializeField] private Button destroyerButton;
        [SerializeField] private TextMeshProUGUI destroyerCountText;

        [Header("Buy Hint UI")]
        [SerializeField] private GameObject buyHintUI;
        [SerializeField] private TextMeshProUGUI hintPriceText;
        [SerializeField] private Button buyHintButton;
        [SerializeField] private Button buyHintByAdsButton;
        [SerializeField] private Button closeBuyHintButton;

        [Header("Buy Grid UI")]
        [SerializeField] private GameObject buyGridUI;
        [SerializeField] private TextMeshProUGUI gridPriceText;
        [SerializeField] private Button buyGridButton;
        [SerializeField] private Button buyGridByAdsButton;
        [SerializeField] private Button closeBuyGridButton;

        [Header("Buy Destroyer UI")]
        [SerializeField] private GameObject buyDestroyerUI;
        [SerializeField] private TextMeshProUGUI destroyerPriceText;
        [SerializeField] private Button buyDestroyerButton;
        [SerializeField] private Button buyDestroyerByAdsButton;
        [SerializeField] private Button closeBuyDestroyerButton;
        [SerializeField] private Button cancelEraseButton;
        public GameObject destroyerMessage;

        [Header("Prices")]
        [SerializeField] private int hintPrice = 50;
        [SerializeField] private int gridPrice = 50;
        [SerializeField] private int destroyerPrice = 50;

        private int hintCount = 0;
        private int gridCount = 0;
        public int destroyerCount = 0;

        private LevelState previousLevelState;

        [Tooltip("Eraser animation shown over the arrow it removes.")]
        public GameObject eraserVisualPrefab;

        private const string HintCountKey = "HintCount";
        private const string GridCountKey = "GridCount";
        public const string DestroyerCountKey = "DestroyerCount";

        void Start()
        {
            uiManager = LevelManager.Instance.uiManager;

            hintCount = PlayerPrefs.GetInt(HintCountKey, 2);
            gridCount = PlayerPrefs.GetInt(GridCountKey, 2);
            destroyerCount = PlayerPrefs.GetInt(DestroyerCountKey, 2);

            UpdateHintCountText();
            UpdateGridCountText();
            UpdateDestroyerCountText();

            if (hintPriceText != null) hintPriceText.text = hintPrice.ToString();
            if (gridPriceText != null) gridPriceText.text = gridPrice.ToString();
            if (destroyerPriceText != null) destroyerPriceText.text = destroyerPrice.ToString();

            hintButton?.onClick.AddListener(HintButtonClicked);
            gridButton?.onClick.AddListener(GridButtonClicked);
            destroyerButton?.onClick.AddListener(DestroyerButtonClicked);

            buyHintButton?.onClick.AddListener(BuyHintButtonClicked);
            buyHintByAdsButton?.onClick.AddListener(BuyHintByAdsButtonClicked);
            closeBuyHintButton?.onClick.AddListener(CloseBuyHintUI);

            buyGridButton?.onClick.AddListener(BuyGridButtonClicked);
            buyGridByAdsButton?.onClick.AddListener(BuyGridByAdsButtonClicked);
            closeBuyGridButton?.onClick.AddListener(CloseBuyGridUI);

            buyDestroyerButton?.onClick.AddListener(BuyDestroyerButtonClicked);
            buyDestroyerByAdsButton?.onClick.AddListener(BuyDestroyerByAdsButtonClicked);
            closeBuyDestroyerButton?.onClick.AddListener(CloseBuyDestroyerUI);
            cancelEraseButton?.onClick.AddListener(CancelEraseButton);
            RefreshLockUI();
        }

        [Header("Locked until its unlock level")]
        [SerializeField] private GameObject hintLockedIndicator;
        [SerializeField] private GameObject hintCounterParent;
        [SerializeField] private GameObject destroyerLockedIndicator;
        [SerializeField] private GameObject eraserCounterParent;

        public void RefreshLockUI()
        {
            var ftue = FTUEManager.Instance;
            SetLocked(ftue != null && !ftue.IsHintUnlocked(), hintButton, hintLockedIndicator, hintCounterParent);
            SetLocked(ftue != null && !ftue.IsEraserUnlocked(), destroyerButton, destroyerLockedIndicator, eraserCounterParent);
        }

        private static void SetLocked(bool locked, Button button, GameObject indicator, GameObject counter)
        {
            if (button != null) button.interactable = !locked;
            if (indicator != null) indicator.SetActive(locked);
            if (counter != null) counter.SetActive(!locked);
        }

        public bool CanShowHint()
        {
            return hintCount > 0;
        }

        public bool CanShowGrid()
        {
            return gridCount > 0;
        }

        public bool CanShowDestroyer()
        {
            return destroyerCount > 0;
        }

        public void AddHint(int amount = 1)
        {
            hintCount += amount;
            PlayerPrefs.SetInt(HintCountKey, hintCount);
            PlayerPrefs.Save();
            UpdateHintCountText();
        }

        public void AddGrid(int amount = 1)
        {
            gridCount += amount;
            PlayerPrefs.SetInt(GridCountKey, gridCount);
            PlayerPrefs.Save();
            UpdateGridCountText();
        }

        public void AddDestroyer(int amount = 1)
        {
            destroyerCount += amount;
            PlayerPrefs.SetInt(DestroyerCountKey, destroyerCount);
            PlayerPrefs.Save();
            UpdateDestroyerCountText();
        }

        public void ShowHint()
        {
            Debug.Log("Show Hint");

            bool hintShown = LevelManager.Instance.FindLineCanBeRemove();

            if (!hintShown)
            {
                Debug.Log("Show Hint: no valid arrows available, hint not consumed.");
                return;
            }

            hintCount--;
            PlayerPrefs.SetInt(HintCountKey, hintCount);
            PlayerPrefs.Save();
            UpdateHintCountText();

            FTUEManager.Instance?.CompleteHintTutorial();
            LevelManager.Instance.HideTutorial();
        }

        public void ShowGrid()
        {
            Debug.Log("Show Grid");

            gridCount--;
            PlayerPrefs.SetInt(GridCountKey, gridCount);
            PlayerPrefs.Save();
            UpdateGridCountText();

            LevelManager.Instance.ShowGrid();
        }

        public void ShowDestroyer()
        {
            DestroyerFunctionality();
        }

        private void DestroyerFunctionality()
        {
            // Add destroyer functionality here later.
            destroyerMessage.SetActive(true);
            Debug.Log("Show Destroyer");
            LevelManager.Instance.eraserActive = true;
            LevelManager.Instance.AdvanceEraserTutorialStep();
        }

        #region UI Things

        private void ShowBuyHintUI(int _hintOrGrid = 0) // 0 for hint, 1 for grid, 2 for destroyer
        {
            SoundManager.Instance.PlaySound("button");

            previousLevelState = LevelManager.Instance.levelState;
            LevelManager.Instance.levelState = LevelState.Paused;

            if (buyHintUI != null) buyHintUI.SetActive(false);
            if (buyGridUI != null) buyGridUI.SetActive(false);
            if (buyDestroyerUI != null) buyDestroyerUI.SetActive(false);

            if (_hintOrGrid == 0)
            {
                if (buyHintUI != null) buyHintUI.SetActive(true);
            }
            else if (_hintOrGrid == 1)
            {
                if (buyGridUI != null) buyGridUI.SetActive(true);
            }
            else if (_hintOrGrid == 2)
            {
                if (buyDestroyerUI != null) buyDestroyerUI.SetActive(true);
            }
        }

        private void HintButtonClicked()
        {
            if (CanShowHint())
            {
                ShowHint();
            }
            else
            {
                if (BoosterWallet.TryUse(BoosterWallet.Type.Hint)) { AddHint(); ShowHint(); } else ShowBuyHintUI(0);
            }
        }

        private void GridButtonClicked()
        {
            if (CanShowGrid())
            {
                ShowGrid();
            }
            else
            {
                if (BoosterWallet.TryUse(BoosterWallet.Type.Shuffle)) { AddGrid(); ShowGrid(); } else ShowBuyHintUI(1);
            }
        }

        private void DestroyerButtonClicked()
        {
            if (CanShowDestroyer())
            {
                ShowDestroyer();
            }
            else
            {
                if (BoosterWallet.TryUse(BoosterWallet.Type.Hammer)) { AddDestroyer(); ShowDestroyer(); } else ShowBuyHintUI(2);
            }
        }

        private void CloseBuyHintUI()
        {
            if (buyHintUI != null) buyHintUI.SetActive(false);

            SoundManager.Instance.PlaySound("close");
            LevelManager.Instance.levelState = previousLevelState;
        }

        private void CloseBuyGridUI()
        {
            if (buyGridUI != null) buyGridUI.SetActive(false);

            SoundManager.Instance.PlaySound("close");
            LevelManager.Instance.levelState = previousLevelState;
        }

        private void CloseBuyDestroyerUI()
        {
            if (buyDestroyerUI != null) buyDestroyerUI.SetActive(false);

            SoundManager.Instance.PlaySound("close");
            LevelManager.Instance.levelState = previousLevelState;
        }

        public void CancelEraseButton()
        {
            LevelManager.Instance.eraserActive = false;
            destroyerMessage.SetActive(false);
            // Cancelling mid-tutorial goes back to its first step
            LevelManager.Instance.HideTutorial();
            LevelManager.Instance.ShowTutorial();
        }

        private void BuyHintButtonClicked()
        {
            SoundManager.Instance.PlaySound("button");

            if (uiManager.coins >= hintPrice)
            {
                uiManager.SpendCoins(hintPrice);
                AddHint();
                CloseBuyHintUI();
            }
            else
            {
                //uiManager.ShowStorePanel();
                BoosterWallet.RequestMore(BoosterWallet.Type.Hint, () => { if (BoosterWallet.TryUse(BoosterWallet.Type.Hint)) { AddHint(); CloseBuyHintUI(); } });
            }
        }

        private void BuyHintByAdsButtonClicked()
        {
            Debug.Log("BuyHint From Here");

            AdsAdapter.showRewardedVideoWithDelay(() =>
            {
                AddHint();
                CloseBuyHintUI();
            });
        }

        private void BuyGridButtonClicked()
        {
            SoundManager.Instance.PlaySound("button");

            if (uiManager.coins >= gridPrice)
            {
                uiManager.SpendCoins(gridPrice);
                AddGrid();
                CloseBuyGridUI();
            }
            else
            {
                //uiManager.ShowStorePanel();
                BoosterWallet.RequestMore(BoosterWallet.Type.Shuffle, () => { if (BoosterWallet.TryUse(BoosterWallet.Type.Shuffle)) { AddGrid(); CloseBuyGridUI(); } });
            }
        }

        private void BuyGridByAdsButtonClicked()
        {
            Debug.Log("Buy Grid From Here");

            AdsAdapter.showRewardedVideoWithDelay(() =>
            {
                AddGrid();
                CloseBuyGridUI();
            });
        }

        private void BuyDestroyerButtonClicked()
        {
            SoundManager.Instance.PlaySound("button");

            if (uiManager.coins >= destroyerPrice)
            {
                uiManager.SpendCoins(destroyerPrice);
                AddDestroyer();
                CloseBuyDestroyerUI();
            }
            else
            {
                //uiManager.ShowStorePanel();
                BoosterWallet.RequestMore(BoosterWallet.Type.Hammer, () => { if (BoosterWallet.TryUse(BoosterWallet.Type.Hammer)) { AddDestroyer(); CloseBuyDestroyerUI(); } });
            }
        }

        private void BuyDestroyerByAdsButtonClicked()
        {
            Debug.Log("Buy Destroyer From Here");

            AdsAdapter.showRewardedVideoWithDelay(() =>
            {
                AddDestroyer();
                CloseBuyDestroyerUI();
            });
        }

        #endregion

        private void UpdateHintCountText()
        {
            if (hintCountText != null)
                hintCountText.text = hintCount.ToString();
        }

        private void UpdateGridCountText()
        {
            if (gridCountText != null)
                gridCountText.text = gridCount.ToString();
        }

        public void UpdateDestroyerCountText()
        {
            if (destroyerCountText != null)
                destroyerCountText.text = destroyerCount.ToString();
        }
    }
}