using System;
using DG.Tweening;
using UnityEngine;

namespace UI.Views.Elements.Animations
{
    public sealed class MoveToPathTween
    {
        private Sequence _sequence;
        
        public void MoveThroughPoints(RectTransform target, RectTransform[] points, float timePerSegment, Action onComplete)
        {
            Kill();
            
            _sequence = DOTween.Sequence();

            for (int i = 0; i < points.Length; i++)
            {
                var point = points[i];

                _sequence.Append(target.DOAnchorPos(point.anchoredPosition, timePerSegment)
                                       .SetEase(Ease.Linear))
                         .OnComplete(() =>
                          {
                              onComplete?.Invoke();
                          });

                _sequence.Join(target.DOLocalRotate(point.localEulerAngles, timePerSegment));
            }
        }

        public void Kill()
        {
            _sequence?.Kill();
        }
    }
}