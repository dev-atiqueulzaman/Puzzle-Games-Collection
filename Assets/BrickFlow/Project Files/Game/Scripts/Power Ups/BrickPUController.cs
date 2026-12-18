using System.Collections.Generic;
using UnityEngine;
using BrickFlow.IAPStore;
using System.Collections;

namespace BrickFlow
{
    [BrickStaticUnload]
    public class BrickPUController : MonoBehaviour
    {
        private static BrickPUController instance;

        [BrickDrawReference]
        [SerializeField] BrickPUDatabase database;

        [BrickLineSpacer("Sounds")]
        [SerializeField] AudioClip activateSound;

        public static BrickPUBehavior[] ActivePowerUps { get; private set; }
        public static BrickPUUIController PowerUpsUIController { get; private set; }
        public static BrickPUBehavior SelectedPU { get; private set; }

        private static Dictionary<BrickPUType, BrickPUBehavior> powerUpsLink;

        public static event PowerUpCallback Used;

        private Transform behaviorsContainer;

        public GameObject popup;

        public void Init()
        {
#if MODULE_POWERUPS
            instance = this;

            behaviorsContainer = new GameObject("[POWER UPS]").transform;
            behaviorsContainer.gameObject.isStatic = true;

            BrickPUSettings[] powerUpSettings = database.PowerUps;
            ActivePowerUps = new BrickPUBehavior[powerUpSettings.Length];
            powerUpsLink = new Dictionary<BrickPUType, BrickPUBehavior>();

            for (int i = 0; i < ActivePowerUps.Length; i++)
            {
                BrickPUSettings settings = powerUpSettings[i];

                // Initialise power ups
                settings.InitialiseSave();
                settings.Init();

                // Spawn behavior object 
                GameObject powerUpBehaviorObject = Instantiate(settings.BehaviorPrefab, behaviorsContainer);
                powerUpBehaviorObject.transform.ResetLocal();

                BrickPUBehavior powerUpBehavior = powerUpBehaviorObject.GetComponent<BrickPUBehavior>();
                powerUpBehavior.InitialiseSettings(settings);

                ActivePowerUps[i] = powerUpBehavior;

                // Add power up to dictionary
                powerUpsLink.Add(settings.Type, ActivePowerUps[i]);

                powerUpBehaviorObject.gameObject.SetActive(false);
            }
#else
            Debug.LogError("[PU Controller]: Module Define isn't active!");
#endif
        }

        public void InitBehaviors()
        {
            foreach (BrickPUBehavior powerUp in ActivePowerUps)
            {
                powerUp.gameObject.SetActive(true);
                powerUp.Init();
            }

            BrickUIGame gameUI = BrickUIController.GetPage<BrickUIGame>();

            PowerUpsUIController = gameUI.PowerUpsUIController;
            PowerUpsUIController.Init(this);
        }

        public static void OnLevelLoaded(int levelIndex)
        {
            PowerUpsUIController?.OnLevelLoaded(levelIndex + 1);

            for (int i = 0; i < ActivePowerUps.Length; i++)
            {
                ActivePowerUps[i].OnLevelLoaded();
            }
        }

        public static void OnLevelEnded()
        {
            UnselectPowerUp();

            for (int i = 0; i < ActivePowerUps.Length; i++)
            {
                ActivePowerUps[i].OnLevelEnded();
            }

            PowerUpsUIController?.OnLevelFinished();
        }

        public static bool PurchasePowerUp(BrickPUType powerUpType)
        {
            if (powerUpsLink.ContainsKey(powerUpType))
            {
                BrickPUBehavior powerUpBehavior = powerUpsLink[powerUpType];
                if (powerUpBehavior.Settings.HasEnoughCurrency())
                {
                    BrickCurrencyController.Substract(powerUpBehavior.Settings.BrickCurrencyType, powerUpBehavior.Settings.Price, "PUPurchase");

                    powerUpBehavior.Settings.Save.Amount += powerUpBehavior.Settings.PurchaseAmount;

                    BrickSaveController.MarkAsSaveIsRequired();

                    PowerUpsUIController?.RedrawPanels();

                    return true;
                }
                else
                {
                    Debug.Log("Not Enough Currency");

                    //if (BrickUIController.HasPage<BrickUIStore>())
                    //{
                    //    BrickUIController.ShowPage<BrickUIStore>();

                    //    return false;
                    //}
                    instance.StartCoroutine(instance.ActivatePopup());
                }
            }
            else
            {
                Debug.LogWarning(string.Format("[Power Ups]: Power up with type {0} isn't registered.", powerUpType));
            }

            return false;
        }

        IEnumerator ActivatePopup()
        {
            popup.SetActive(true);
            yield return new WaitForSecondsRealtime(2f);
            popup.SetActive(false);
        }

        // Shared booster wallet type for a power up, or null when the wallet has no match
        public static BoosterWallet.Type? WalletTypeOf(BrickPUType powerUpType)
        {
            switch (powerUpType)
            {
                case BrickPUType.FreezeTimer: return BoosterWallet.Type.Freeze;
                case BrickPUType.Hammer: return BoosterWallet.Type.Hammer;
                case BrickPUType.Magnet: return BoosterWallet.Type.Magnet;
                default: return null;
            }
        }

        // Moves one booster from the shared wallet into this power up's own stock
        public static bool TryDrainWallet(BrickPUType powerUpType)
        {
            var walletType = WalletTypeOf(powerUpType);
            if (!walletType.HasValue || !BoosterWallet.TryUse(walletType.Value)) return false;
            AddPowerUp(powerUpType, 1);
            return true;
        }

        public static void AddPowerUp(BrickPUType powerUpType, int amount)
        {
            if (powerUpsLink.ContainsKey(powerUpType))
            {
                BrickPUBehavior powerUpBehavior = powerUpsLink[powerUpType];

                powerUpBehavior.Settings.Save.Amount += amount;

                BrickSaveController.MarkAsSaveIsRequired();

                PowerUpsUIController?.RedrawPanels();
            }
            else
            {
                Debug.LogWarning(string.Format("[Power Ups]: Power up with type {0} isn't registered.", powerUpType));
            }
        }

        public static void SetPowerUpAmount(BrickPUType powerUpType, int amount)
        {
            if (powerUpsLink.ContainsKey(powerUpType))
            {
                BrickPUBehavior powerUpBehavior = powerUpsLink[powerUpType];

                powerUpBehavior.Settings.Save.Amount = amount;

                BrickSaveController.MarkAsSaveIsRequired();

                PowerUpsUIController?.RedrawPanels();
            }
            else
            {
                Debug.LogWarning(string.Format("[Power Ups]: Power up with type {0} isn't registered.", powerUpType));
            }
        }

        public static bool SelectPowerUp(BrickPUType powerUpType)
        {
            if (powerUpsLink.ContainsKey(powerUpType))
            {
                BrickPUBehavior powerUpBehavior = powerUpsLink[powerUpType];

                if (SelectedPU == powerUpBehavior)
                {
                    SelectedPU.OnDeselected();

                    PowerUpsUIController?.OnPowerUpUnselected(SelectedPU);

                    SelectedPU = null;

                    return false;
                }

                if (!powerUpBehavior.IsBusy)
                {
                    if (SelectedPU != null)
                    {
                        SelectedPU.OnDeselected();

                        PowerUpsUIController?.OnPowerUpUnselected(SelectedPU);

                        SelectedPU = null;
                    }

                    powerUpBehavior.OnSelected();

                    PowerUpsUIController?.OnPowerUpSelected(powerUpBehavior);

                    SelectedPU = powerUpBehavior;

                    return true;
                }
            }
            else
            {
                Debug.LogWarning(string.Format("[Power Ups]: Power up with type {0} isn't registered.", powerUpType));
            }

            return false;
        }

        public static void ApplyToElement(BrickIClickableObject clickableObject, Vector3 clickPosition)
        {
            if (SelectedPU != null)
            {
                if (SelectedPU.ApplyToElement(clickableObject, clickPosition))
                {
                    BrickPUSettings settings = SelectedPU.Settings;

                    BrickHaptic.Play(BrickHaptic.HAPTIC_HARD);

                    if (instance.activateSound != null)
                        BrickAudioController.PlaySound(settings.CustomAudioClip.Handle(instance.activateSound));

                    settings.Save.Amount--;

                    BrickSaveController.MarkAsSaveIsRequired();

                    PowerUpsUIController?.OnPowerUpUsed(SelectedPU);

                    Used?.Invoke(settings.Type);
                }

                PowerUpsUIController?.OnPowerUpUnselected(SelectedPU);

                SelectedPU.OnDeselected();
                SelectedPU = null;
            }
        }

        public static void UnselectPowerUp()
        {
            if (SelectedPU != null)
            {
                SelectedPU.OnDeselected();

                PowerUpsUIController?.OnPowerUpUnselected(SelectedPU);

                SelectedPU = null;
            }
        }

        public static bool UsePowerUp(BrickPUType powerUpType)
        {
            if (powerUpsLink.ContainsKey(powerUpType))
            {
                BrickPUBehavior powerUpBehavior = powerUpsLink[powerUpType];
                if (!powerUpBehavior.IsBusy)
                {
                    if (powerUpBehavior.Activate())
                    {
                        BrickPUSettings settings = powerUpBehavior.Settings;

                        if (instance.activateSound != null)
                            BrickAudioController.PlaySound(settings.CustomAudioClip.Handle(instance.activateSound));

                        settings.Save.Amount--;

                        BrickSaveController.MarkAsSaveIsRequired();

                        PowerUpsUIController?.OnPowerUpUsed(powerUpBehavior);

                        Used?.Invoke(powerUpType);

                        return true;
                    }
                }
            }
            else
            {
                Debug.LogWarning(string.Format("[Power Ups]: Power up with type {0} isn't registered.", powerUpType));
            }

            return false;
        }

        public static void ResetPowerUp(BrickPUType powerUpType)
        {
            if (powerUpsLink.ContainsKey(powerUpType))
            {
                BrickPUBehavior powerUpBehavior = powerUpsLink[powerUpType];

                powerUpBehavior.Settings.Save.Amount = 0;

                BrickSaveController.MarkAsSaveIsRequired();

                PowerUpsUIController?.RedrawPanels();
            }
            else
            {
                Debug.LogWarning(string.Format("[Power Ups]: Power up with type {0} isn't registered.", powerUpType));
            }
        }

        public static void ResetPowerUps()
        {
            foreach (BrickPUBehavior powerUp in ActivePowerUps)
            {
                powerUp.Settings.Save.Amount = 0;

                BrickSaveController.MarkAsSaveIsRequired();
            }

            PowerUpsUIController?.RedrawPanels();
        }

        public static int GetPUAmount(BrickPUType powerUpType)
        {
            if (powerUpsLink.ContainsKey(powerUpType))
            {
                return powerUpsLink[powerUpType].Settings.Save.Amount;
            }

            return 0;
        }

        public static BrickPUBehavior GetPowerUpBehavior(BrickPUType powerUpType)
        {
            if (powerUpsLink.ContainsKey(powerUpType))
            {
                return powerUpsLink[powerUpType];
            }

            Debug.LogWarning(string.Format("[Power Ups]: Power up with type {0} isn't registered.", powerUpType));

            return null;
        }

        public static void ResetBehaviors()
        {
            for (int i = 0; i < ActivePowerUps.Length; i++)
            {
                ActivePowerUps[i].ResetBehavior();
            }
        }

        [BrickButton("Give Test Amount")]
        public void GiveDebugAmount()
        {
            if (!Application.isPlaying)
                return;

            for (int i = 0; i < ActivePowerUps.Length; i++)
            {
                ActivePowerUps[i].Settings.Save.Amount = 999;
            }

            PowerUpsUIController?.RedrawPanels();
        }

        [BrickButton("Reset Amount")]
        public void ResetDebugAmount()
        {
            if (!Application.isPlaying)
                return;

            for (int i = 0; i < ActivePowerUps.Length; i++)
            {
                ActivePowerUps[i].Settings.Save.Amount = 0;
            }

            PowerUpsUIController?.RedrawPanels();
        }

        private static void UnloadStatic()
        {
            Used = null;

            powerUpsLink = null;

            ActivePowerUps = null;
            PowerUpsUIController = null;
            SelectedPU = null;
        }

        public delegate void PowerUpCallback(BrickPUType powerUpType);
    }
}

// -----------------
// PU Controller v1.2.1
// -----------------

// Changelog
// v 1.2.1
// • Added notch offset on mobile devices
// • Added Show, Hide methods to BrickPUUIController
// v 1.2
// • Added isDirty state for UI panels (redraws automatically in Update)
// • Added visuals for busy state
// v 1.1
// • Added ResetPowerUp, ResetPowerUps, SetPowerUpAmount, GetPowerUpBehavior methods
// v 1.0
// • Basic PU logic