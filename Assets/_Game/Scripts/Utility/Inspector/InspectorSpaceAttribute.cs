using System;

namespace Source.Scripts.Utility.Inspector
{
    [AttributeUsage(AttributeTargets.Method, Inherited = true)]
    public sealed class InspectorSpaceAttribute : Attribute
    {
        public InspectorSpaceAttribute(float height = 8f)
        {
            Height = height;
        }

        public float Height { get; }
    }
}
