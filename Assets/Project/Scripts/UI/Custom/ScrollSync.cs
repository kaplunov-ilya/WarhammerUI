using UnityEngine;
using UnityEngine.UI;

namespace UI.Custom
{
    public sealed class ScrollSync  : MonoBehaviour
    {
        [SerializeField] private ScrollRect _scrollRect;
        [SerializeField] private CustomScrollSlider _slider;

        private RectTransform Content => _scrollRect.content;
        private RectTransform Viewport => _scrollRect.viewport;
        
        private void Awake()
        {
            _slider.OnValueChanged += OnSliderChanged;
        }

        private void Update()
        {
            float scrollValue = 1f - _scrollRect.verticalNormalizedPosition;
            _slider.SetValue(scrollValue);
            UpdateVisibility();
        }
        
        private void UpdateVisibility()
        {
            float contentHeight = Content.rect.height;
            float viewportHeight = Viewport.rect.height;

            bool needScroll = contentHeight > viewportHeight + 0.01f;

            _slider.SetVisible(needScroll);
        }

        private void OnSliderChanged(float value)
        {
            _scrollRect.verticalNormalizedPosition = 1f - value;
        }
    }
}