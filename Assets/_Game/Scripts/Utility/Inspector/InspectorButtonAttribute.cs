using System;

namespace Source.Scripts.Utility.Inspector
{
    [AttributeUsage(AttributeTargets.Method, Inherited = true)]
    public sealed class InspectorButtonAttribute : Attribute
    {
        public InspectorButtonAttribute()
        {
        }

        public InspectorButtonAttribute(string label)
        {
            Label = label;
        }

        public string Label { get; }
    }
}
