using UnityEngine;

namespace BrickFlow
{
    public abstract class BrickBaseTutorial : MonoBehaviour, BrickITutorial
    {
        [SerializeField] 
        protected BrickTutorialID tutorialId;
        public BrickTutorialID BrickTutorialID => tutorialId;

        [SerializeField] bool autoInitialise;

        public abstract bool IsActive { get; }
        public abstract bool IsFinished { get; }
        public abstract int Progress { get; }

        protected bool isInitialised;
        public bool IsInitialised => isInitialised;

        private void OnEnable()
        {
            BrickTutorialController.RegisterTutorial(this);
        }

        private void OnDisable()
        {
            BrickTutorialController.RemoveTutorial(this);
        }

        private void Start()
        {
            if (autoInitialise)
                Init();
        }

        public abstract void Init();

        public abstract void StartTutorial();
        public abstract void FinishTutorial();

        public abstract void Unload();
    }
}