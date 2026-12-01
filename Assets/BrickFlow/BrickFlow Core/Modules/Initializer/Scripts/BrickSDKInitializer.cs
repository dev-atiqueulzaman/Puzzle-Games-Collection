using System.Collections;
using UnityEngine;

namespace BrickFlow
{
    public class BrickSDKInitializer : MonoBehaviour
    {
        private BrickSDKBehavior[] behaviors;
        private BrickSDKTaskBehavior[] tasksBehaviors;

        private bool isCompleted;

        public void Init()
        {
            isCompleted = false;

            behaviors = GetComponents<BrickSDKBehavior>();
            foreach (BrickSDKBehavior behavior in behaviors)
            {
                behavior?.Init();
            }

            tasksBehaviors = GetComponents<BrickSDKTaskBehavior>();
            foreach (BrickSDKTaskBehavior taskBehavior in tasksBehaviors)
            {
                taskBehavior?.Init(this);

                BrickGameLoading.AddTask(taskBehavior.Task);
            }

//#if UNITY_EDITOR
            //OnTasksCompleted();
//#else
            StartCoroutine(TasksCheck());
//#endif
        }

        private IEnumerator TasksCheck()
        {
            while (!isCompleted)
            {
                yield return null;

                bool completed = true;
                foreach (BrickSDKTaskBehavior taskBehavior in tasksBehaviors)
                {
                    if(taskBehavior == null) continue;

                    if (!taskBehavior.Task.IsFinished)
                        completed = false;
                }

                if (completed)
                    OnTasksCompleted();
            }
        }

        private void OnTasksCompleted()
        {
            if (isCompleted) return;

            isCompleted = true;

            foreach (BrickSDKBehavior behavior in behaviors)
            {
                behavior?.OnUserConsentReceived();
            }
        }
    }
}
