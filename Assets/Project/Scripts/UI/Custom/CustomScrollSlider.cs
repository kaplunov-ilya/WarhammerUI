using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace UI.Custom
{
    public sealed class CustomScrollSlider : MonoBehaviour, IDragHandler, IBeginDragHandler
    {
        [SerializeField] private RectTransform _handle;
        [SerializeField] private RectTransform _track;

        private float _value;

        public Action<float> OnValueChanged;

        public void SetValue(float value, bool notify = false)
        {
            _value = Mathf.Clamp01(value);
            UpdateHandle();

            if (notify)
                OnValueChanged?.Invoke(_value);
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            UpdateFromPointer(eventData);
        }

        public void OnDrag(PointerEventData eventData)
        {
            UpdateFromPointer(eventData);
        }

        public void SetVisible(bool visible)
        {
            _track.gameObject.SetActive(visible);
        }

        private void UpdateFromPointer(PointerEventData eventData)
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                _track,
                eventData.position,
                eventData.pressEventCamera,
                out Vector2 localPoint
                );

            float height = _track.rect.height;

            float normalized = Mathf.InverseLerp(
                -height * 0.5f,
                height * 0.5f,
                localPoint.y
                );

            SetValue(normalized, true);
        }

        private void UpdateHandle()
        {
            float height = _track.rect.height;

            Vector2 pos = _handle.anchoredPosition;
            pos.y = Mathf.Lerp(-height * 0.5f, height * 0.5f, _value);
            _handle.anchoredPosition = pos;
        }
    }
}