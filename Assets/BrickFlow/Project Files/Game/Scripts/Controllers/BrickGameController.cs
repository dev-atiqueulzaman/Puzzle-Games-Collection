using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BrickFlow
{
    public class BrickGameController : MonoBehaviour
    {
        [SerializeField] BrickUIController uiController;

        private static BrickParticlesController particlesController;
        private static BrickFloatingTextController floatingTextController;
        private static BrickLevelController levelController;
        private static BrickSkinController skinController;
        private static BrickRaycastController raycastController;
        private static BrickPUController puController;
        private static BrickTutorialController tutorialController;

        private static bool isGameActivated;
        public static bool IsGameActivated => isGameActivated;

        private static bool isGameFinished;
        private static bool isRevived;

        private static bool isPausedForBackground;
        public static bool IsPausedForBackground => isPausedForBackground;

        private Coroutine backgroundResumeRoutine;

        private static BrickTweenCase boostersTweenCase;
        private static BrickTweenCase waitTweenCase;

        private void Awake()
        {
            BrickGameData gameData = BrickGameData.Data;
            if (gameData == null)
                Debug.LogError("BrickGameData is null. Please add the Game Settings component to the Project Init Settings and link Game Data scriptable object.");

            // Cache components
            gameObject.CacheComponent(out particlesController);
            gameObject.CacheComponent(out floatingTextController);
            gameObject.CacheComponent(out levelController);
            gameObject.CacheComponent(out skinController);
            gameObject.CacheComponent(out raycastController);
            gameObject.CacheComponent(out puController);
            gameObject.CacheComponent(out tutorialController);

            // Initialize UI Controller to let other classes use BrickUIController.GetPage method
            uiController.Init();

            // Initialize other controlles
            particlesController.Init();
            floatingTextController.Init();
            skinController.Init();
            raycastController.Init();

            puController.Init();
            puController.InitBehaviors();

            levelController.Init(gameData.BrickLevelDatabase);

            tutorialController.Init();

            // Initialize currency cloud and pages
            uiController.InitPages();

            // Mark game as inactive
            isGameActivated = false;
            isGameFinished = false;
            isRevived = false;

            AdsAdapter.showBanner();
            //AdsManager.EnableBanner();
        }

        private void OnEnable()
        {
            BrickRaycastController.OnObjectTouched += OnObjectTouched;
        }

        private void OnDisable()
        {
            BrickRaycastController.OnObjectTouched -= OnObjectTouched;
        }

        private void Start()
        {
            
            int levelIndex = BrickActiveSession.Current.DisplayLevelIndex;

            // Display default page
            BrickUIController.ShowPage<BrickUIGame>();

            BrickPUController.OnLevelLoaded(levelIndex);

            waitTweenCase = BrickUIController.WaitForPopupsClose(() =>
            {
                // Enable tutorials
                BrickTutorialController.ActivateTutorial(BrickTutorialController.GetTutorial(BrickTutorialID.PUExtraTime));
                BrickTutorialController.ActivateTutorial(BrickTutorialController.GetTutorial(BrickTutorialID.PUMagnet));
                BrickTutorialController.ActivateTutorial(BrickTutorialController.GetTutorial(BrickTutorialID.PUHammer));
            });
        }

        private void OnDestroy()
        {
            boostersTweenCase.KillActive();
            waitTweenCase.KillActive();

            // Reset time scale
            Time.timeScale = 1.0f;

            if (isPausedForBackground)
            {
                isPausedForBackground = false;

                if (BrickLevelController.IsLevelLoaded)
                    BrickLevelController.BrickGameplayTimer.Resume("appBackground");
            }
        }

        // Fired by Unity when the app loses/regains focus (minimized, home button, incoming call, etc).
        private void OnApplicationPause(bool pauseStatus)
        {
            if (pauseStatus)
            {
                PauseForBackground();
            }
            else
            {
                if (backgroundResumeRoutine != null)
                    StopCoroutine(backgroundResumeRoutine);

                backgroundResumeRoutine = StartCoroutine(ResumeAfterBackgroundRoutine());
            }
        }

        private void PauseForBackground()
        {
            if (isPausedForBackground)
                return;

            isPausedForBackground = true;

            if (BrickLevelController.IsLevelLoaded)
                BrickLevelController.BrickGameplayTimer.Pause("appBackground");

            // Persist progress immediately in case the app gets killed while backgrounded
            BrickSaveController.Save();
        }

        private IEnumerator ResumeAfterBackgroundRoutine()
        {
            if (!isPausedForBackground)
                yield break;

            // Give the app-open-ad pipeline a couple of frames to react to the foreground event
            yield return null;
            yield return null;

            float elapsed = 0.0f;
            const float maxWait = 8.0f;

            while (IsAppOpenAdShowing() && elapsed < maxWait)
            {
                elapsed += Time.unscaledDeltaTime;

                yield return null;
            }

            isPausedForBackground = false;

            if (BrickLevelController.IsLevelLoaded)
                BrickLevelController.BrickGameplayTimer.Resume("appBackground");

            backgroundResumeRoutine = null;
        }

        private static bool IsAppOpenAdShowing()
        {
            AdsAdapter adsAdapter = AdsAdapter._self;
            if (adsAdapter == null)
                return false;

            if (adsAdapter.adBg != null && adsAdapter.adBg.activeSelf)
                return true;

            if (adsAdapter.adsLoadingPanel != null && adsAdapter.adsLoadingPanel.panel != null && adsAdapter.adsLoadingPanel.panel.activeSelf)
                return true;

            return false;
        }

        public static void GameComplete()
        {
            if (isGameFinished)
                return;

            isGameFinished = true;

            levelController.HandleGameEnd();
            levelController.OnGameCompleted();

            BrickPUController.OnLevelEnded();

            BrickAudioController.PlaySound(BrickAudioController.BrickAudioClips.win);

            OnLevelCompleted();

            BrickUIController.ShowPage<BrickUIComplete>();

            CollectNewFeatures();

            BrickFeatureAnnouncementPopup.ShowAnnouncementIfExists();
        }

        private static void CollectNewFeatures()
        {
            BrickActiveSession activeSession = BrickActiveSession.Current;
            int nextLevelIndex = activeSession.DisplayLevelIndex;

            // Collect PUs
            BrickPUBehavior[] powerUps = BrickPUController.ActivePowerUps;
            foreach(BrickPUBehavior pu in powerUps)
            {
                BrickPUSettings settings = pu.Settings;
                if (settings.RequiredLevel != 0 && !settings.IsUnlocked && (settings.RequiredLevel - 1) == nextLevelIndex)
                {
                    BrickFeatureAnnouncementPopup.RegisterFeature(settings.AnnouncementPopupData);
                }
            }

            // Collect effects
            BrickLevelData levelData = BrickLevelController.BrickLevelDatabase.GetLevel(nextLevelIndex);
            if(levelData != null)
            {
                BrickLevelRemoteConfigData overrideData = BrickRemoteConfigController.TryGetConfig<BrickLevelRemoteConfigData>($"level{nextLevelIndex + 1}");
                if (overrideData != null)
                {
                    if (!string.IsNullOrEmpty(overrideData.hash))
                    {
                        levelData = levelData.DecompressLevel(overrideData.hash);
                    }
                }

                BrickLevelElementData[] levelElements = levelData.LevelElements;
                foreach (BrickLevelElementData levelElement in levelElements)
                {
                    if(levelElement.Type == BrickElementType.Block)
                    {
                        BrickBlockEffectData[] blockEffects = levelElement.BlockEffects;
                        if (!blockEffects.IsNullOrEmpty())
                        {
                            foreach (BrickBlockEffectData blockEffect in blockEffects)
                            {
                                BrickLevelBlockEffectData effectData = BrickLevelController.GetEffectData(blockEffect.Type);
                                if(effectData != null)
                                {
                                    if (!effectData.SaveData.IsAnnounced && effectData.AnnouncementPopupData.ShowAnnouncementPopup)
                                    {
                                        effectData.SaveData.IsAnnounced = true;

                                        BrickFeatureAnnouncementPopup.RegisterFeature(effectData.AnnouncementPopupData);
                                    }
                                }
                            }
                        }
                    }
                    else if(levelElement.Type == BrickElementType.Gate)
                    {
                        BrickGateEffectData[] gateEffects = levelElement.GateEffects;
                        if(!gateEffects.IsNullOrEmpty())
                        {
                            foreach(BrickGateEffectData gateEffect in gateEffects)
                            {
                                BrickLevelGateEffectData effectData = BrickLevelController.GetEffectData(gateEffect.Type);
                                if(effectData != null)
                                {
                                    if (!effectData.SaveData.IsAnnounced && effectData.AnnouncementPopupData.ShowAnnouncementPopup)
                                    {
                                        effectData.SaveData.IsAnnounced = true;

                                        BrickFeatureAnnouncementPopup.RegisterFeature(effectData.AnnouncementPopupData);
                                    }
                                }
                            }
                        }
                    }
                    else if(levelElement.Type == BrickElementType.InteractableObject)
                    {
                        if(levelElement.BrickInteractableObjectData.Type != BrickInteractableObjectType.None)
                        {
                            BrickLevelInteractableObjectData interactableObjectData = BrickLevelController.GetInteractableObject(levelElement.BrickInteractableObjectData.Type);
                            if(interactableObjectData != null)
                            {
                                if (!interactableObjectData.SaveData.IsAnnounced && interactableObjectData.AnnouncementPopupData.ShowAnnouncementPopup)
                                {
                                    interactableObjectData.SaveData.IsAnnounced = true;

                                    BrickFeatureAnnouncementPopup.RegisterFeature(interactableObjectData.AnnouncementPopupData);
                                }
                            }
                        }
                    }
                }
            }
        }

        public static void GameOver(bool allowRevive, float uiDelay = 0.0f)
        {
            if (isGameFinished)
                return;

            if (isRevived)
                allowRevive = false;

            isGameFinished = true;

            levelController.OnLevelFailed();
            levelController.HandleGameEnd();

            BrickPUController.OnLevelEnded();

            BrickAudioController.PlaySound(BrickAudioController.BrickAudioClips.lose);

            if (uiDelay > 0)
            {
                Tween.DelayedCall(uiDelay, () =>
                {
                    BrickUIGameOver.Show(allowRevive);
                });
            }
            else
            {
                BrickUIGameOver.Show(allowRevive);
            }
        }

        public static void Revive(int seconds)
        {
            if (!isGameFinished)
                return;

            isGameFinished = false;
            isRevived = true;

            levelController.OnRevived(seconds);

            BrickAudioController.PlaySound(BrickAudioController.BrickAudioClips.revive);

            BrickUIController.HidePage<BrickUIGameOver>();
        }

        public static void OnLevelCompleted()
        {
            BrickActiveSession currentSession = BrickActiveSession.Current;

            int levelIndex = currentSession.DisplayLevelIndex;
            currentSession.SetLevelIndex(levelIndex + 1);
            global::DailyQuests.ReportWin("brick");

            BrickLevelController.InvokeScenario(BrickLevelScenario.LevelCompleted);
        }

        public static void OnLevelFailed()
        {
            BrickLivesSystem.UnlockLife(true);

            BrickActiveSession currentSession = BrickActiveSession.Current;

            int levelIndex = currentSession.DisplayLevelIndex;

            BrickLevelController.InvokeScenario(BrickLevelScenario.LevelFailed);
        }

        public static void Replay(SimpleCallback onReplayCallback = null)
        {
            if (BrickLivesSystem.Lives > 0 || BrickLivesSystem.InfiniteMode)
            {
                onReplayCallback?.Invoke();

                BrickLivesSystem.LockLife();

                BrickOverlay.Show(0.3f, () =>
                {
                    Unload(() =>
                    {
                        BrickLivesSystem.LockLife();

                        SceneManager.LoadScene(BrickGameConsts.SCENE_GAME);
                    });
                });
            }
            else
            {
                BrickUIAddLivesPanel.Show((lifeRecieved) =>
                {
                    if (lifeRecieved)
                    {
                        onReplayCallback?.Invoke();

                        BrickOverlay.Show(0.3f, () =>
                        {
                            Unload(() =>
                            {
                                BrickLivesSystem.LockLife();

                                SceneManager.LoadScene(BrickGameConsts.SCENE_GAME);
                            });
                        });
                    }
                    else
                    {
                        BrickMusicSource musicSource = BrickMusicSource.ActiveMusicSource;
                        if (musicSource != null)
                            musicSource.Fade(0.2f, 0.3f);

                        BrickOverlay.Show(0.3f, () =>
                        {
                            LoadMenu(() =>
                            {
                                if (musicSource != null)
                                    musicSource.Fade(1, 0.3f);
                            });
                        });
                    }
                });
            }
        }

        public static void OnCompleteRewardRecieved()
        {
            BrickOverlay.Show(0.3f, () =>
            {
                Unload(() =>
                {
                    SceneManager.LoadScene(BrickGameConsts.SCENE_MENU);
                });
            });
        }

        public static void LoadMenu(SimpleCallback unloadCallback = null)
        {
            Unload(() =>
            {
                SceneManager.LoadScene(BrickGameConsts.SCENE_MENU);

                unloadCallback?.Invoke();
            });
        }

        public static void Unload(SimpleCallback onUnloaded)
        {
            BrickGameData gameData = BrickGameData.Data;

            BrickPUController.OnLevelEnded();

            BrickSaveController.Save();

            levelController.UnloadLevel();
            //Debug.Log("Level Index: " + BrickActiveSession.Current.LevelIndex);
            if (BrickActiveSession.Current.LevelIndex < 5)
            {
                onUnloaded?.Invoke();
            }
            else
            {
                AdsAdapter.showInterstitialWithDelayWithCloseEvent(() =>
                {
                    Debug.Log("post close event interstitial from button...");
                    onUnloaded?.Invoke();
                });
            }
            //AdsManager.ShowInterstitial((result) =>
            //{
            //    onUnloaded?.Invoke();
            //}, "Complete");
        }

        private void OnObjectTouched()
        {
            ActivateGame();

            BrickRaycastController.OnObjectTouched -= OnObjectTouched;
        }

        public static void ActivateGame()
        {
            if (isGameActivated)
                return;

            isGameActivated = true;

            levelController.OnGameActivated();
        }
    }
}