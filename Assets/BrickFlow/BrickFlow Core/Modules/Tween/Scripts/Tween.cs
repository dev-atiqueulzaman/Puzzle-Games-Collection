using UnityEngine;
using System.Collections;

namespace BrickFlow
{
    [BrickStaticUnload]
    public class Tween : MonoBehaviour
    {
        private static Tween instance;

        private readonly int TWEEN_UPDATE = (int)BrickUpdateMethod.Update;
        private readonly int TWEEN_FIXED_UPDATE = (int)BrickUpdateMethod.FixedUpdate;
        private readonly int TWEEN_LATE_UPDATE = (int)BrickUpdateMethod.FixedUpdate;

        private static BrickTweensHolder[] tweens;
        public static BrickTweensHolder[] Tweens => tweens;

        private static BrickTweenCaseCollection activeTweenCaseCollection;
        private static bool isActiveTweenCaseCollectionEnabled;

        public void Init(int tweensUpdateCount, int tweensFixedUpdateCount, int tweensLateUpdateCount, bool systemLogs)
        {
            instance = this;

            DontDestroyOnLoad(gameObject);

            tweens = new BrickTweensHolder[]
            {
                new BrickTweensHolder(BrickUpdateMethod.Update, tweensUpdateCount),
                new BrickTweensHolder(BrickUpdateMethod.FixedUpdate, tweensFixedUpdateCount),
                new BrickTweensHolder(BrickUpdateMethod.LateUpdate, tweensLateUpdateCount)
            };
        }

        public static void AddTween(BrickTweenCase tween)
        {
            tweens[tween.UpdateMethodIndex].AddTween(tween);

            if (isActiveTweenCaseCollectionEnabled)
                activeTweenCaseCollection.AddTween(tween);
        }

        public static void Pause(BrickUpdateMethod tweenType)
        {
            tweens[(int)tweenType].Pause();
        }

        public static void PauseAll()
        {
            foreach(BrickTweensHolder tween in tweens)
            {
                tween.Pause();
            }
        }

        public static void Resume(BrickUpdateMethod tweenType)
        {
            tweens[(int)tweenType].Resume();
        }

        public static void ResumeAll()
        {
            foreach (BrickTweensHolder tween in tweens)
            {
                tween.Resume();
            }
        }

        public static void Remove(BrickUpdateMethod tweenType)
        {
            tweens[(int)tweenType].Kill();
        }

        public static void RemoveAll()
        {
            foreach (BrickTweensHolder tween in tweens)
            {
                tween.Kill();
            }
        }

        private void Update()
        {
            tweens[TWEEN_UPDATE].Update(Time.deltaTime, Time.unscaledDeltaTime);
        }

        private void FixedUpdate()
        {
            tweens[TWEEN_FIXED_UPDATE].Update(Time.fixedDeltaTime, Time.fixedUnscaledDeltaTime);
        }

        private void LateUpdate()
        {
            tweens[TWEEN_LATE_UPDATE].Update(Time.deltaTime, Time.unscaledDeltaTime);
        }

        public static void MarkForKilling(BrickTweenCase tween)
        {
            tweens[tween.UpdateMethodIndex].MarkForKilling(tween);
        }

        public static BrickTweenCaseCollection BeginTweenCaseCollection()
        {
            isActiveTweenCaseCollectionEnabled = true;

            activeTweenCaseCollection = new BrickTweenCaseCollection();

            return activeTweenCaseCollection;
        }

        public static void EndTweenCaseCollection()
        {
            isActiveTweenCaseCollectionEnabled = false;
            activeTweenCaseCollection = null;
        }

        #region Custom Tweens
        /// <summary>
        /// Delayed call of delegate.
        /// </summary>
        /// <param name="callback">Callback to call.</param>
        /// <param name="delay">Delay in seconds.</param>
        public static BrickTweenCase DelayedCall(float delay, SimpleCallback callback, bool unscaledTime = false, BrickUpdateMethod tweenType = BrickUpdateMethod.Update)
        {
            if (delay <= 0)
            {
                callback?.Invoke();
                return null;
            }
            else
            {
                return new BrickSystemTweenCases.Default().SetDuration(delay).SetUnscaledMode(unscaledTime).OnComplete(callback).SetUpdateMethod(tweenType).StartTween();
            }
        }

        /// <summary>
        /// Interpolate float value
        /// </summary>
        public static BrickTweenCase DoColor(Color startValue, Color resultValue, float time, BrickSystemTweenCases.ColorCase.TweenColorCallback callback, bool unscaledTime = false, BrickUpdateMethod tweenType = BrickUpdateMethod.Update)
        {
            return new BrickSystemTweenCases.ColorCase(startValue, resultValue, callback).SetDuration(time).SetUnscaledMode(unscaledTime).SetUpdateMethod(tweenType).StartTween();
        }

        /// <summary>
        /// Interpolate float value
        /// </summary>
        public static BrickTweenCase DoFloat(float startValue, float resultValue, float time, BrickSystemTweenCases.Float.TweenFloatCallback callback, float delay = 0.0f, bool unscaledTime = false, BrickUpdateMethod tweenType = BrickUpdateMethod.Update)
        {
            return new BrickSystemTweenCases.Float(startValue, resultValue, callback).SetDelay(delay).SetDuration(time).SetUnscaledMode(unscaledTime).SetUpdateMethod(tweenType).StartTween();
        }

        /// <summary>
        /// Wait for condition
        /// </summary>
        public static BrickTweenCase DoWaitForCondition(BrickSystemTweenCases.Condition.TweenConditionCallback callback, bool unscaledTime = false, BrickUpdateMethod tweenType = BrickUpdateMethod.Update)
        {
            return new BrickSystemTweenCases.Condition(callback).SetDuration(float.MaxValue).SetUnscaledMode(unscaledTime).SetUpdateMethod(tweenType).StartTween();
        }

        /// <summary>
        /// Call function in next frame
        /// </summary>
        public static BrickTweenCase NextFrame(SimpleCallback callback, int framesOffset = 1, bool unscaledTime = true, BrickUpdateMethod updateMethod = BrickUpdateMethod.Update)
        {
            return new BrickSystemTweenCases.NextFrame(callback, framesOffset).SetDuration(float.MaxValue).SetUnscaledMode(unscaledTime).SetUpdateMethod(updateMethod).StartTween();
        }

        /// <summary>
        /// Invoke coroutine from non-monobehavior script
        /// </summary>
        public static Coroutine InvokeCoroutine(IEnumerator enumerator)
        {
            if (instance == null) return null;

            return instance.StartCoroutine(enumerator);
        }

        /// <summary>
        /// Stop custom coroutine
        /// </summary>
        public static void StopCustomCoroutine(Coroutine coroutine)
        {
            if (instance == null) return;

            instance.StopCoroutine(coroutine);
        }
        #endregion

        public static void DestroyObject()
        {
            // Stop all coroutines
            if(instance != null)
                instance.StopAllCoroutines();

            foreach (BrickTweensHolder tween in tweens)
            {
                tween.Unload();
            }
        }

        private static void UnloadStatic()
        {
            instance = null;

            if(!tweens.IsNullOrEmpty())
            {
                foreach (BrickTweensHolder tween in tweens)
                {
                    tween.Unload();
                }
            }

            activeTweenCaseCollection = null;
            isActiveTweenCaseCollectionEnabled = false;
        }
    }

    public enum BrickUpdateMethod
    {
        Update = 0,
        FixedUpdate = 1,
        LateUpdate = 2
    }
}