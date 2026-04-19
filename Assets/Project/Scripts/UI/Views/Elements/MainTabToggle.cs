using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UI.Views.Elements
{
    public sealed class MainTabToggle : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField] private Toggle _toggle;
        [SerializeField] private Image _glow;
        
        [SerializeField] private TMP_Text _text;
        [SerializeField] private List<Image> _decors;

        [SerializeField] private List<GameObject> _objectsForSelected;
        [SerializeField] private List<GameObject> _objectsForDisabled;
        
        [SerializeField] private Color _textColorDisable;
        [SerializeField] private Color _textColorSelected;
        
        [SerializeField] private Color _decorsColorSelected;
        [SerializeField] private Color _decorsColorDisable;

        public Toggle.ToggleEvent OnEvent => _toggle.onValueChanged;

        public void OnValueChanged(bool isSelected)
        {
            if (isSelected)
                SetSelected();
            else
                SetDisable();
        }
        
        public void SetDisable()
        {
            _toggle.isOn= false;
            SetStateObjects(false, _decorsColorDisable);
            
            _text.color = _textColorDisable;
        }

        public void SetSelected()
        {
            _toggle.SetIsOnWithoutNotify(true);
            SetStateObjects(true, _decorsColorSelected);
            _text.color = _textColorSelected;
        }

        private void SetStateObjects(bool isSelected, Color colorDecors)
        {
            foreach (var obj in _objectsForSelected)
            {
                obj.SetActive(isSelected);
            }

            foreach (var obj in _objectsForDisabled)
            {
                obj.SetActive(!isSelected);
            }
            
            foreach (var decor in _decors)
            {
                decor.color = colorDecors;
            }
        }

        public void OnPointerEnter(PointerEventData eventData) => _glow.gameObject.SetActive(true);

        public void OnPointerExit(PointerEventData eventData) => _glow.gameObject.SetActive(false);
    }
}