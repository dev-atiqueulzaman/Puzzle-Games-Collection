using System.Collections.Generic;

namespace BrickFlow
{
    public class BrickTweenCaseCollection
    {
        private List<BrickTweenCase> tweenCases = new List<BrickTweenCase>();
        public List<BrickTweenCase> TweenCases => tweenCases;

        private SimpleCallback tweensCompleted;

        public void AddTween(BrickTweenCase tweenCase)
        {
            tweenCase.OnComplete(OnTweenCaseComplete);

            tweenCases.Add(tweenCase);
        }

        public bool IsComplete()
        {
            for(int i = 0; i < tweenCases.Count; i++)
            {
                if (!tweenCases[i].IsCompleted)
                    return false;
            }

            return true;
        }

        public void Complete()
        {
            for (int i = 0; i < tweenCases.Count; i++)
            {
                tweenCases[i].Complete();
            }
        }

        public void Kill()
        {
            for (int i = 0; i < tweenCases.Count; i++)
            {
                tweenCases[i].Kill();
            }
        }

        public void OnComplete(SimpleCallback callback)
        {
            tweensCompleted += callback;
        }

        private void OnTweenCaseComplete()
        {
            for (int i = 0; i < tweenCases.Count; i++)
            {
                if (!tweenCases[i].IsCompleted)
                    return;
            }

            if (tweensCompleted != null)
                tweensCompleted.Invoke();
        }

        public static BrickTweenCaseCollection operator +(BrickTweenCaseCollection caseCollection, BrickTweenCase tweenCase)
        {
            if(caseCollection == null)
                caseCollection = new BrickTweenCaseCollection();

            caseCollection.AddTween(tweenCase);

            return caseCollection;
        }
    }
}
