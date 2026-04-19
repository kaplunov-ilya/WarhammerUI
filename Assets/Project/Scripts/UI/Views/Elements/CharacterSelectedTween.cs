using UI.Views.Elements.Animations;
using UnityEngine;
using UnityEngine.EventSystems;

namespace UI.Views.Elements
{
    public sealed class CharacterSelectedTween : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField] private RectTransform _transform;
        
        [SerializeField] private RectTransform _startPos;
        [SerializeField] private RectTransform _endPos;

        private readonly MoveTransformTween _moveTransformTween = new();

        public void OnPointerEnter(PointerEventData eventData)
        {
            _moveTransformTween.MoveTo(_transform, _endPos.anchoredPosition, 0.2f);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            _moveTransformTween.MoveTo(_transform, _startPos.anchoredPosition, 0.2f);
        }
        
        private void OnDestroy()
        {
            _moveTransformTween.KillTween();
        }
    }
}