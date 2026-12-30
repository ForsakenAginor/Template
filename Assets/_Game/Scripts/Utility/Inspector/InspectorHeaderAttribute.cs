using System;

namespace Source.Scripts.Utility.Inspector
{
    [AttributeUsage(AttributeTargets.Method, Inherited = true)]
    public sealed class InspectorHeaderAttribute : Attribute
    {
        public InspectorHeaderAttribute(string header)
        {
            Header = header;
        }

        public string Header { get; }
    }
}
