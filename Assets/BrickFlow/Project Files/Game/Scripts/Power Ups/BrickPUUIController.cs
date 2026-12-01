using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BrickFlow
{
    public class BrickPUUIController : MonoBehaviour
    {
        [SerializeField] Transform containerTransform;
        [SerializeField] GameObject itemPrefab;

        [Space]
        [SerializeField] RectTransform floatingTextRectTransform;
        [SerializeField] TextMeshProUGUI floatingText;
        [SerializeField] float floatingTextDelay = 1.0f;
        [SerializeField] BrickEase.Type floatingTextEasing = BrickEase.Type.QuartOut;

        [Space]
        [SerializeField] bool showSelectionPanel;
        [SerializeField] GameObject selectionPanelObject;
        [SerializeField] Image selectionIconImage;
        [SerializeField] TextMeshProUGUI selectionDescriptionText;
        [SerializeField] Button selectionCloseButton;

        private BrickPUController powerUpController;

        private BrickPUUIBehavior[] uiBehaviors;
        public BrickPUUIBehavior[] UIBehaviors => uiBehaviors;

        private float defaultFloatingTextWidth;
        private Vector2 defaultFloatingTextPosition;
        private BrickTweenCase floatingTextTweenCase;
        private RectTransform rectTransform;

        public void Init(BrickPUController powerUpController)
        {
            this.powerUpController = powerUpController;

            rectTransform = (RectTransform)transform;

            defaultFloatingTextPosition = floatingTextRectTransform.anchoredPosition;
            defaultFloatingTextWidth = floatingTextRectTransform.sizeDelta.x;

            // Create UI elements
            BrickPUBehavior[] activePowerUps = BrickPUController.ActivePowerUps;
            uiBehaviors = new BrickPUUIBehavior[activePowerUps.Length];

            for (int i = 0; i < activePowerUps.Length; i++)
            {
                GameObject itemObject = Instantiate(itemPrefab, containerTransform);

                uiBehaviors[i] = itemObject.GetComponent<BrickPUUIBehavior>();
                uiBehaviors[i].Initialise(activePowerUps[i]);
            }

            if(showSelectionPanel)
            {
                selectionCloseButton.onClick.AddListener(OnSelectionCloseButtonClicked);
            }
        }

        private void Update()
        {
            foreach(BrickPUUIBehavior uiBehavior in uiBehaviors)
            {
                if (uiBehavior.Behavior.IsDirty)
                {
                    uiBehavior.Redraw();
                }
            }
        }

        public void OnLevelLoaded(int levelNumber)
        {
            for (int i = 0; i < uiBehaviors.Length; i++)
            {
                if(uiBehaviors[i].Behavior.IsActive())
                {
                    uiBehaviors[i].Activate();
                    uiBehaviors[i].SetBlockState(levelNumber);
                }
                else
                {
                    uiBehaviors[i].Disable();
                }

                uiBehaviors[i].OnLevelStarted(levelNumber);
            }
        }

        public void OnLevelFinished()
        {
            for (int i = 0; i < uiBehaviors.Length; i++)
            {
                if (uiBehaviors[i].Behavior.IsActive())
                {
                    uiBehaviors[i].Behavior.ResetBehavior();
                    uiBehaviors[i].OnLevelFinished();
                    uiBehaviors[i].Redraw();
                }
            }
        }

        public void OnPowerUpUsed(BrickPUBehavior powerUpBehavior)
        {
            RedrawPanels();

            string floatingMessageText = powerUpBehavior.GetFloatingMessage();
            if (!string.IsNullOrEmpty(floatingMessageText))
                SpawnFloatingText(floatingMessageText);
        }

        public void SpawnFloatingText(string text)
        {
            floatingTextTweenCase.KillActive();

            floatingTextRectTransform.gameObject.SetActive(true);

            floatingText.text = text;
            floatingText.ForceMeshUpdate();

            float prefferedHeight = LayoutUtility.GetPreferredHeight(floatingText.rectTransform);

            floatingTextRectTransform.sizeDelta = new Vector2(defaultFloatingTextWidth, prefferedHeight);
            floatingTextRectTransform.anchoredPosition = defaultFloatingTextPosition;

            floatingTextTweenCase = floatingTextRectTransform.DOAnchoredPosition(new Vector2(defaultFloatingTextPosition.x, defaultFloatingTextPosition.y + 50), floatingTextDelay).SetEasing(floatingTextEasing).OnComplete(() =>
            {
                floatingTextRectTransform.gameObject.SetActive(false);
            });
        }

        public void RedrawPanels()
        {
            for (int i = 0; i < uiBehaviors.Length; i++)
            {
                if (uiBehaviors[i] != null)
                    uiBehaviors[i].Redraw();
            }
        }

        public void OnPowerUpUnselected(BrickPUBehavior selectedPU)
        {
            if (showSelectionPanel)
            {
                selectionPanelObject.SetActive(false);
            }
        }

        public void OnPowerUpSelected(BrickPUBehavior selectedPU)
        {
            if(showSelectionPanel)
            {
                BrickPUSettings settings = selectedPU.Settings;

                selectionPanelObject.SetActive(true);
                selectionIconImage.sprite = settings.Icon;
                selectionDescriptionText.text = settings.Description;
            }
        }

        public void HidePanels()
        {
            foreach (BrickPUUIBehavior uiBehavior in uiBehaviors)
            {
                if (uiBehavior != null)
                    uiBehavior.gameObject.SetActive(false);
            }
        }

        public void HidePanel(BrickPUType puType)
        {
            foreach (BrickPUUIBehavior uiBehavior in uiBehaviors)
            {
                if (uiBehavior != null)
                {
                    if (uiBehavior.Settings.Type == puType)
                    {
                        uiBehavior.gameObject.SetActive(false);

                        break;
                    }
                }
            }
        }

        public void ShowPanels()
        {
            foreach (BrickPUUIBehavior uiBehavior in uiBehaviors)
            {
                if (uiBehavior != null)
                {
                    if (uiBehavior.IsActive)
                    {
                        uiBehavior.gameObject.SetActive(true);
                    }
                }
            }
        }

        public void ShowPanel(BrickPUType puType)
        {
            foreach (BrickPUUIBehavior uiBehavior in uiBehaviors)
            {
                if (uiBehavior != null && uiBehavior.IsActive && uiBehavior.Settings.Type == puType)
                {
                    uiBehavior.gameObject.SetActive(true);

                    break;
                }
            }
        }

        public BrickPUUIBehavior GetPanel(BrickPUType puType)
        {
            foreach (BrickPUUIBehavior uiBehavior in uiBehaviors)
            {
                if (uiBehavior != null && uiBehavior.Settings.Type == puType)
                {
                    return uiBehavior;
                }
            }

            return null;
        }

        private void OnSelectionCloseButtonClicked()
        {
            selectionPanelObject.gameObject.SetActive(false);

            BrickPUController.UnselectPowerUp();
        }
    }
}
