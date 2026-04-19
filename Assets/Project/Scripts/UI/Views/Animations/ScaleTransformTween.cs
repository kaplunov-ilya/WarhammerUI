using DG.Tweening;
using UnityEngine;

namespace UI.Views.Elements.Animations
{
    public sealed class ScaleTransformTween
    {
        private Tween _moveTween;
        
        public void ScaleTo(RectTransform rect, Vector2 endScale, float duration)
        {
            KillTween();
            
            _moveTween = rect.DOScale(endScale, duration)
                             .SetEase(Ease.OutQuad);
        }

        public void KillTween()
        {
            _moveTween?.Kill();
        }
    }
}