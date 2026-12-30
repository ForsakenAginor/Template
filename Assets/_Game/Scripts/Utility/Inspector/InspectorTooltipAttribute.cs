using System;

namespace Source.Scripts.Utility.Inspector
{
    [AttributeUsage(AttributeTargets.Method, Inherited = true)]
    public sealed class InspectorTooltipAttribute : Attribute
    {
        public InspectorTooltipAttribute(string tooltip)
        {
            Tooltip = tooltip;
        }

        public string Tooltip { get; }
    }
}
