using System;

namespace Source.Scripts.Utility.Inspector
{
    [AttributeUsage(AttributeTargets.Method, Inherited = true)]
    public sealed class InspectorButtonGroupAttribute : Attribute
    {
        public InspectorButtonGroupAttribute(string name)
        {
            Name = name;
        }

        public string Name { get; }
    }
}
