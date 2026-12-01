using System;

namespace BrickFlow
{
    [AttributeUsage(AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
    public class BrickButtonAttribute : Attribute
    {
        private string text;
        public string Text => text;

        private object[] methodParams;
        public object[] Params => methodParams;

        private string visibilityConditionName;
        public string VisabilityConditionName => visibilityConditionName;

        private BrickButtonVisibility visibilityOption;
        public BrickButtonVisibility VisibilityOption => visibilityOption;
        
        public BrickButtonAttribute()
        {
            text = null;
            methodParams = null;

            visibilityConditionName = null;
        }

        public BrickButtonAttribute(string text = null, params object[] methodParams)
        {
            this.text = text;
            this.methodParams = methodParams;

            visibilityConditionName = null;
        }

        public BrickButtonAttribute(string text = null, string visibilityMethodName = "", BrickButtonVisibility visibilityOption = BrickButtonVisibility.ShowIf, params object[] methodParams)
        {
            this.text = text;
            this.visibilityConditionName = visibilityMethodName;
            this.visibilityOption = visibilityOption;
            this.methodParams = methodParams;
        }
    }

    public enum BrickButtonVisibility
    {
        ShowIf = 0,
        HideIf = 1
    }
}
