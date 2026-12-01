using System;

namespace BrickFlow
{
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
    public class BrickHelpButtonAttribute : Attribute
    {
        public string Name { get; private set; }
        public string URL { get; private set; }

        public BrickHelpButtonAttribute(string name, string url)
        {
            Name = name;
            URL = url;
        }
    }
}
