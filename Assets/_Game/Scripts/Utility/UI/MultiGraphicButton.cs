using UnityEngine;
using UnityEngine.UI;

namespace Source.Scripts.Utility.UI
{
    public class MultiGraphicButton : Button
    {
        [SerializeField] private Graphic[] _allGraphics;

        public Graphic[] AdditionalGraphics => _allGraphics;

        protected override void DoStateTransition(SelectionState state, bool instant)
        {
            base.DoStateTransition(state, instant);

            if (isActiveAndEnabled == false)
                return;

            Color targetColor = state switch
            {
                SelectionState.Highlighted => colors.highlightedColor,
                SelectionState.Pressed => colors.pressedColor,
                SelectionState.Selected => colors.selectedColor,
                SelectionState.Disabled => colors.disabledColor,
                _ => colors.normalColor
            };
            TintAdditionalGraphics(targetColor, instant ? 0f : colors.fadeDuration);
        }

        protected override void InstantClearState()
        {
            base.InstantClearState();
            TintAdditionalGraphics(Color.white, 0f);
        }

        private void TintAdditionalGraphics(Color tint, float duration)
        {
            if (_allGraphics == null)
                return;

            foreach (Graphic graphic in _allGraphics)
            {
                if (graphic != null)
                    graphic.CrossFadeColor(tint, duration, true, true);
            }
        }
    }
}
