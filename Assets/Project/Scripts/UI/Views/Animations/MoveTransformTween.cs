using DG.Tweening;
using UnityEngine;

namespace UI.Views.Elements.Animations
{
    public sealed class MoveTransformTween
    {
        private Tween _moveTween;
        
        public void MoveTo(RectTransform rect, Vector2 targetPos, float duration)
        {
            KillTween();
            
            _moveTween = rect.DOAnchorPos(targetPos, duration)
                             .SetEase(Ease.OutQuad);
        }

        public void KillTween()
        {
            _moveTween?.Kill();
        }
    }
}