using System;
using System.Collections.Generic;
using UnityEngine;

namespace BrickFlow
{
    [BrickStaticUnload]
    public class BrickLevelController : MonoBehaviour
    {
        public static readonly BrickEase.Type BLOCK_MOVE_EASE_TYPE = BrickEase.Type.QuadIn;
        public static readonly float BLOCK_MOVE_DURATION = 0.25f;

        [SerializeField] BrickEnvironmentData environmentData;

        private static BrickLevelController levelController;

        private static BrickLevelSkinData skinData;

        private static BrickLevelDatabase levelDatabase;
        public static BrickLevelDatabase BrickLevelDatabase => levelDatabase;

        public static BrickLevelRepresentation BrickLevelRepresentation { get; private set; }
        public static bool IsLevelLoaded { get; private set; } = false;

        private static BrickBlockMovementManager movementManager;

        public static BrickGameplayTimer BrickGameplayTimer { get; private set; }

        public static event SimpleCallback LevelLoaded;
        public static event LevelScenarioDelegate LevelScenarioChanged;

        public void Init(BrickLevelDatabase levelDatabase)
        {
            levelController = this;

            if (levelDatabase == null)
                Debug.LogError("Level database is not set. Please check the Game Data scriptable object.");

            BrickLevelController.levelDatabase = levelDatabase;

            levelDatabase.Init();

            movementManager = new BrickBlockMovementManager();

            BrickGameplayTimer = new BrickGameplayTimer();
            BrickGameplayTimer.OnTimerFinished += OnGameplayTimerFinished;

            IsLevelLoaded = false;

            skinData = (BrickLevelSkinData)BrickSkinController.Instance.GetSelectedSkin<BrickLevelSkinDatabase>();
            skinData.BrickBlocksVisualsData.Init();

            BrickActiveSession activeSession = BrickActiveSession.Current;

            int displayedLevelIndex = activeSession.DisplayLevelIndex;
            int levelIndex = activeSession.GetLevelIndex(displayedLevelIndex);

            LoadLevel(displayedLevelIndex, levelIndex, activeSession.FirstStart);
        }

        public void HandleGameEnd()
        {
            BrickRaycastController.Disable();

            OnObjectReleased();

            BrickAudioController.PlaySound(BrickAudioController.BrickAudioClips.blockPick);

            BrickGameplayTimer.Pause();

            List<BrickLevelBlockBehavior> blocks = BrickLevelRepresentation.ActiveBlocks;
            foreach (BrickLevelBlockBehavior block in blocks)
            {
                if (block.HasActiveEffect())
                {
                    List<BrickBlockEffectBehavior> effects = block.Effects;
                    foreach (BrickBlockEffectBehavior effect in effects)
                    {
                        effect.OnGameEnded();
                    }
                }
            }
        }

        public void OnGameCompleted()
        {
            BrickActiveSession activeSession = BrickActiveSession.Current;
            activeSession.OnLevelCompleted();

            BrickSaveController.MarkAsSaveIsRequired();
        }

        public void OnRevived(int seconds)
        {
            BrickGameplayTimer.AdjustTime(seconds);
            BrickGameplayTimer.Resume();

            BrickRaycastController.Enable();

            List<BrickLevelBlockBehavior> blocks = BrickLevelRepresentation.ActiveBlocks;
            foreach (BrickLevelBlockBehavior block in blocks)
            {
                if (block.HasActiveEffect())
                {
                    List<BrickBlockEffectBehavior> effects = block.Effects;
                    foreach (BrickBlockEffectBehavior effect in effects)
                    {
                        effect.OnRevived();
                    }
                }
            }
        }

        private void FixedUpdate()
        {
            if (BrickGameController.IsPausedForBackground)
                return;

            MovementUpdate();
        }

        public void LoadLevel(int displayedLevelIndex, int levelIndex, bool firstStart)
        {
            if (IsLevelLoaded)
                UnloadLevel();

            BrickLevelData levelData = BrickLevelDatabase.GetLevel(levelIndex);

            BrickLevelRemoteConfigData overrideData = BrickRemoteConfigController.TryGetConfig<BrickLevelRemoteConfigData>($"level{displayedLevelIndex + 1}");
            if (overrideData != null)
            {
                if (!string.IsNullOrEmpty(overrideData.hash))
                {
                    levelData = levelData.DecompressLevel(overrideData.hash);
                }

                // Apply remove config override
                if (overrideData.duration > 0)
                {
                    levelData.ApplyDurationOverride(overrideData.duration);
                }
            }

            BrickChainManager.Init();
            BrickRopesManager.Init();

            BrickLevelRepresentation = new BrickLevelRepresentation(levelData, environmentData);

            BrickLevelRepresentation.SpawnEnvironment();
            BrickLevelRepresentation.SpawnInteractiveObjects();
            BrickLevelRepresentation.SpawnBlocks();

            movementManager.SetLevelRepresentation(BrickLevelRepresentation);

            RepositionCamera();

            InitTimer();

            IsLevelLoaded = true;
            LevelLoaded?.Invoke();

            BrickLevelController.InvokeScenario(BrickLevelScenario.LevelStarted);

            BrickActiveSession activeSession = BrickActiveSession.Current;
            activeSession.OnLevelStarted(levelData);

            BrickSavePresets.CreateSave("Level " + (displayedLevelIndex + 1).ToString("0000"), "Levels");
        }

        public void OnLevelFailed()
        {

        }

        public void OnGameActivated()
        {
            BrickGameplayTimer.Start();

            List<BrickLevelBlockBehavior> blocks = BrickLevelRepresentation.ActiveBlocks;
            foreach (BrickLevelBlockBehavior block in blocks)
            {
                if (block.HasActiveEffect())
                {
                    List<BrickBlockEffectBehavior> effects = block.Effects;
                    foreach (BrickBlockEffectBehavior effect in effects)
                    {
                        effect.OnGameStarted();
                    }
                }
            }
        }

        private void RepositionCamera()
        {
            Camera mainCamera = Camera.main;
            if (mainCamera != null)
            {
                BrickCameraController cameraController = mainCamera.GetComponent<BrickCameraController>();
                if (cameraController != null)
                {
                    Bounds bounds = BrickLevelRepresentation.LevelBounds;

                    cameraController.REPOSITION(bounds.center, bounds.size);
                }
            }
        }

        public void UnloadLevel()
        {
            if (!IsLevelLoaded)
                return;

            IsLevelLoaded = false;
            LevelLoaded = null;
        }

        #region Movement
        private void MovementUpdate()
        {
            movementManager.FixedUpdate();

            if (movementManager.IsBlockPicked && Time.frameCount % 3 == 0)
            {
                // Check if block can be picked
                BrickLevelBlockBehavior levelBlockBehavior = movementManager.BlockBehavior;

                bool IsMovementAllowed(BrickLevelBlockBehavior levelBlockBehavior)
                {
                    IEnumerable<(BrickGateDirection.Type, BrickGateBehavior)> nearGates = BrickLevelRepresentation.BrickEnvironmentSpawner.NearGates(levelBlockBehavior, movementManager.BrickMovementMatrix);
                    foreach (var gates in nearGates)
                    {
                        BrickGateBehavior gateBehavior = gates.Item2;
                        BrickGateDirection.Type direction = gates.Item1;

                        if (direction != BrickGateDirection.Type.None && gateBehavior != null)
                        {
                            BrickGateDirection gateDirection = BrickGateDirection.DIRECTIONS[(int)direction];

                            bool isAllowedToGoThrough = levelBlockBehavior.OnGateEntered(gateBehavior, gateDirection);
                            if (isAllowedToGoThrough)
                            {
                                return true;
                            }
                        }
                    }

                    return false;
                }

                if (IsMovementAllowed(levelBlockBehavior))
                {
                    OnObjectReleased();
                }
                else
                {
                    if (levelBlockBehavior.MoveMultiplyObjects())
                    {
                        List<BrickLevelBlockBehavior> linkedBlocks = levelBlockBehavior.GetLinkedBlocks();
                        if (!linkedBlocks.IsNullOrEmpty())
                        {
                            foreach (BrickLevelBlockBehavior linkedBlock in linkedBlocks)
                            {
                                if (IsMovementAllowed(linkedBlock))
                                {
                                    OnObjectReleased();

                                    break;
                                }
                            }
                        }
                    }
                }
            }
        }

        public static void OnObjectPicked(BrickLevelBlockBehavior levelBlockBehavior)
        {
            if (levelBlockBehavior.IsCollected)
                return;

            movementManager.PickObject(levelBlockBehavior);

            if (levelBlockBehavior.MoveMultiplyObjects())
            {
                movementManager.LinkObjects(levelBlockBehavior.GetLinkedBlocks());
            }

            if (movementManager.IsBlockPicked)
            {
                List<BrickInteractableObjectBehavior> interactableObject = BrickLevelRepresentation.InteractableObjects;
                foreach (BrickInteractableObjectBehavior interactable in interactableObject)
                {
                    interactable.OnBlockPicked(levelBlockBehavior);
                }
            }
        }

        public static void TryToCollectBlock(BrickLevelBlockBehavior levelBlockBehavior, BrickMovementMatrix movementMatrix, SimpleCallback onCollected = null)
        {
            if (levelBlockBehavior != null)
            {
                IEnumerable<(BrickGateDirection.Type, BrickGateBehavior)> nearGates = BrickLevelRepresentation.BrickEnvironmentSpawner.NearGates(levelBlockBehavior, movementMatrix);
                foreach (var gates in nearGates)
                {
                    BrickGateBehavior gateBehavior = gates.Item2;
                    BrickGateDirection.Type direction = gates.Item1;

                    if (direction != BrickGateDirection.Type.None && gateBehavior != null)
                    {
                        BrickGateDirection gateDirection = BrickGateDirection.DIRECTIONS[(int)direction];

                        bool isAllowedToGoThrough = levelBlockBehavior.OnGateEntered(gateBehavior, gateDirection);
                        if (isAllowedToGoThrough)
                        {
                            BrickBlockClip blockClip = new BrickBlockClip(levelBlockBehavior.MeshRenderer, gateBehavior.transform.position + gateDirection.ClipOffset, gateDirection.DirectionNormal);
                            BrickBlockDestructionParticle blockDestructionParticle = new BrickBlockDestructionParticle(levelBlockBehavior, levelBlockBehavior.ColorData.Material, gateBehavior, gateDirection);

                            int elementsSize = gateDirection.GetAlignedSize(levelBlockBehavior.Figure);

                            levelBlockBehavior.OnBlockCollected();
                            levelBlockBehavior.transform.DOMove(levelBlockBehavior.transform.position + gateDirection.GetMoveOffset(levelBlockBehavior.Figure), BrickLevelController.BLOCK_MOVE_DURATION * elementsSize).SetEasing(BrickLevelController.BLOCK_MOVE_EASE_TYPE).OnComplete(() =>
                            {
                                // Disable object
                                levelBlockBehavior.gameObject.SetActive(false);
                                levelBlockBehavior.DisableEffects();

                                blockClip.Destroy();
                                blockDestructionParticle.Stop();

                                if (BrickLevelRepresentation.AllBlocksCleared)
                                {
                                    BrickGameController.GameComplete();
                                }

                                onCollected?.Invoke();
                            });


                            OnBlockDestructed(levelBlockBehavior);
                            OnBlockCollected(levelBlockBehavior, gateBehavior);
                        }
                    }
                }
            }
        }

        public static void OnObjectReleased()
        {
            BrickLevelBlockBehavior pickedBlock = movementManager.BlockBehavior;
            if (pickedBlock != null)
            {
                List<BrickBlockMovementManager.LinkedObjectData> linkedObjects = movementManager.LinkedObjects;
                List<BrickInteractableObjectBehavior> interactableObject = BrickLevelRepresentation.InteractableObjects;

                movementManager.SnapToClosestPosition();

                TryToCollectBlock(pickedBlock, movementManager.BrickMovementMatrix);

                if (!linkedObjects.IsNullOrEmpty())
                {
                    foreach (BrickBlockMovementManager.LinkedObjectData linkedObject in linkedObjects)
                    {
                        TryToCollectBlock(linkedObject.Block, movementManager.BrickMovementMatrix);

                        foreach (BrickInteractableObjectBehavior interactable in interactableObject)
                        {
                            interactable.OnBlockReleased(linkedObject.Block);
                        }
                    }
                }

                foreach (BrickInteractableObjectBehavior interactable in interactableObject)
                {
                    interactable.OnBlockReleased(pickedBlock);
                }

                movementManager.ReleaseObject();
                BrickAudioController.PlaySound(BrickAudioController.BrickAudioClips.blockPick);
            }
        }

        public static void OnBlockDestructed(BrickLevelBlockBehavior destructedBlock)
        {
            BrickLevelRepresentation.OnBlockDestructed(destructedBlock);

            List<BrickLevelBlockBehavior> activeBlocks = BrickLevelRepresentation.ActiveBlocks;
            foreach (BrickLevelBlockBehavior block in activeBlocks)
            {
                block.OnBlockDestructed(destructedBlock);
            }

            List<BrickGateBehavior> gates = BrickLevelRepresentation.BrickEnvironmentSpawner.Gates;
            foreach (BrickGateBehavior gate in gates)
            {
                gate.OnBlockDestructed(destructedBlock);
            }
        }

        public static void OnBlockCollected(BrickLevelBlockBehavior collectedBlock, BrickGateBehavior gateBehavior)
        {
            BrickHaptic.Play(BrickHaptic.HAPTIC_HARD);

            List<BrickLevelBlockBehavior> activeBlocks = BrickLevelRepresentation.ActiveBlocks;
            foreach (BrickLevelBlockBehavior block in activeBlocks)
            {
                block.OnBlockEnteredGate(collectedBlock, gateBehavior);
            }

            List<BrickGateBehavior> gates = BrickLevelRepresentation.BrickEnvironmentSpawner.Gates;
            foreach (BrickGateBehavior gate in gates)
            {
                gate.OnBlockEntered(collectedBlock);
            }

            BrickAudioController.PlaySound(BrickAudioController.BrickAudioClips.blockDestroy);
        }
        #endregion

        #region Timer
        private static void InitTimer()
        {
            float time = BrickLevelRepresentation.BrickLevelData.Duration;

            BrickGameplayTimer.SetMaxTime(time);
        }

        private void Update()
        {
            BrickGameplayTimer.Update();
        }

        private static void OnGameplayTimerFinished()
        {
            // This check prevents game over when the level is completed but animation is not finished yet
            if (BrickLevelRepresentation.AllBlocksCleared)
                return;

            BrickGameController.GameOver(true);
        }

        #endregion

        public static BrickLevelBlockEffectData GetEffectData(BrickBlockEffectType effectType)
        {
            return levelDatabase.GetEffectData(effectType);
        }

        public static BrickLevelGateEffectData GetEffectData(BrickGateEffectType effectType)
        {
            return levelDatabase.GetEffectData(effectType);
        }

        public static BrickLevelInteractableObjectData GetInteractableObject(BrickInteractableObjectType objectType)
        {
            return levelDatabase.GetInteractableObjectData(objectType);
        }

        public static BrickBlocksVisualsData GetBlocksVisualsData()
        {
            return skinData.BrickBlocksVisualsData;
        }

        public static BrickBlockColorData GetBlockColorData(BrickBlockColor blockColor)
        {
            return skinData.BrickBlocksVisualsData.GetColorData(blockColor);
        }

        public static BrickBlockData GetBlockData(BrickBlockType blockType)
        {
            return skinData.BrickBlocksVisualsData.GetBlockData(blockType);
        }

        private void OnDrawGizmosSelected()
        {
            if (!Application.isPlaying)
                return;

            BrickLevelRepresentation?.DrawGizmos();
        }

        public static void InvokeOrWait(SimpleCallback loadCallback)
        {
            if (IsLevelLoaded)
            {
                loadCallback?.Invoke();
            }
            else
            {
                LevelLoaded += loadCallback;
            }
        }

        public static void InvokeScenario(BrickLevelScenario scenario)
        {
            LevelScenarioChanged?.Invoke(scenario);
        }

        private static void UnloadStatic()
        {
            LevelLoaded = null;
            LevelScenarioChanged = null;
        }

        public delegate void LevelScenarioDelegate(BrickLevelScenario type);
    }
}
