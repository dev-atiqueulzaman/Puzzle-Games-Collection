using UnityEngine;
using BrickFlow.IAPStore;

namespace BrickFlow
{
    public class BrickUIGame : BrickUIPage
    {
        [BrickBoxGroup("References", "References")]
        [SerializeField] RectTransform safeArea_RectTransform;

        [BrickBoxGroup("Top Panel", "Top Panel")]
        [SerializeField] BrickCurrencyUIPanelSimple coins_Panel;

        [BrickBoxGroup("Top Panel")]
        [SerializeField] BrickTimerVisualiser gameplay_Timer;
        public BrickTimerVisualiser BrickGameplayTimer => gameplay_Timer;

        [BrickBoxGroup("Top Panel")]
        [SerializeField] BrickLevelPanel level_Panel;

        [BrickBoxGroup("Gameplay")]
        [SerializeField] BrickPUUIController powerUps_UIController;
        public BrickPUUIController PowerUpsUIController => powerUps_UIController;

        [BrickBoxGroup("Message Box")]
        [SerializeField] BrickMessageBox message_Box;
        public BrickMessageBox BrickMessageBox => message_Box;

        public override void Init()
        {
            coins_Panel.Init();
            message_Box.Init();

            BrickNotchSaveArea.RegisterRectTransform(safeArea_RectTransform);

            level_Panel.Init(BrickActiveSession.Current.DisplayLevelIndex);

            coins_Panel.AddButton.onClick.AddListener(AddCoinsButton);
        }

        public override void PlayHideAnimation()
        {
            gameplay_Timer.Hide();

            coins_Panel.Disable();

            BrickUIController.OnPageClosed(this);
        }

        public override void PlayShowAnimation()
        {
            gameplay_Timer.Show(BrickLevelController.BrickGameplayTimer);

            coins_Panel.Activate();

            BrickUIController.OnPageOpened(this);
        }

        public void AddCoinsButton()
        {
            BrickUIController.ShowPage<BrickUIStore>();

            BrickAudioController.PlaySound(BrickAudioController.BrickAudioClips.buttonSound);
        }
    }
}
