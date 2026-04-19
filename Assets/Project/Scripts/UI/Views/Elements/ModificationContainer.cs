using System;
using Entity.Ability.Modifications.Data;
using TMPro;
using UI.Views.Elements.Animations;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UI.Views.Elements
{
    public sealed class ModificationContainer : DragAndDropElement
    {
        [SerializeField] private Image _backgroundImage;
        [SerializeField] private Image _backgroundTypeImage;
        [SerializeField] private Image _typeIconImage;
        [SerializeField] private Image _selectionImage;
        [SerializeField] private GameObject _currentModifDecor;
        [SerializeField] private TMP_Text _nameModification;
        [SerializeField] private TMP_Text _nameTypeModification;
        
        [Header("Animations")]
        [SerializeField] private RectTransform _transform;
        [SerializeField] private RectTransform _startPos;
        [SerializeField] private RectTransform _endPos;

        private readonly MoveTransformTween _moveTransformTween = new();
        private readonly ScaleTransformTween _scaleTransformTween = new();
        
        private bool _isActive;

        private event Action<ModificationData> Enter;
        
        public ModificationData Data { get; private set; }

        public void SetEnterAction(Action<ModificationData> enterAction) => Enter = enterAction;

        public void SetInfo(ModificationData data, Sprite iconType, Color color, string nameTypeModification)
        {
            Data = data;
            
            _backgroundTypeImage.color = color;
            _typeIconImage.sprite = iconType;
            
            _nameModification.text = data.UIConfig.Name;
            _nameTypeModification.text = nameTypeModification;
        }

        public void SetCurrentModification(bool isSelected)
        {
            _currentModifDecor.gameObject.SetActive(isSelected);
        }

        public void SetSelection(bool isSelected)
        {
            _moveTransformTween.MoveTo(_transform, 
                                       isSelected ? _endPos.anchoredPosition : _startPos.anchoredPosition,
                                       0.2f);

            _selectionImage.gameObject.SetActive(isSelected);
        }
        
        public void SetEnableState(bool enable)
        {
            if (enable)
                EnableState();
            else
                DisableState();
            
        }

        private void EnableState()
        {
            SetAlphaToColor(_backgroundImage, 1f);
            SetAlphaToColor(_typeIconImage, 1f);
            SetAlphaToColor(_backgroundTypeImage, 1f);
            
            SetAlphaToText(_nameModification, 1f);
            SetAlphaToText(_nameTypeModification, 0.7f);
        }

        private void DisableState()
        {
            SetAlphaToColor(_backgroundImage, 0.2f);
            SetAlphaToColor(_typeIconImage, 0.5f);
            SetAlphaToColor(_backgroundTypeImage, 0.65f);
            
            SetAlphaToText(_nameModification, 0.5f);
            SetAlphaToText(_nameTypeModification, 0.2f);
        }

        private void SetAlphaToColor(Image image, float alpha)
        {
            var c = image.color;
            c.a = alpha;
            image.color = c;
        }
        
        private void SetAlphaToText(TMP_Text text, float alpha)
        {
            var c = text.color;
            c.a = alpha;
            text.color = c;
        }
        
        public override void OnPointerEnter(PointerEventData eventData)
        {
            Enter?.Invoke(Data);
          
            if(Data.OwnerAbility != null)
                return;
            
            _moveTransformTween.MoveTo(_transform, _endPos.anchoredPosition, 0.2f);
            _scaleTransformTween.ScaleTo(_transform, new Vector2(1.1f,1.1f), 0.2f);
        }

        public override void OnPointerExit(PointerEventData eventData)
        {
            base.OnPointerExit(eventData);
            
            if(Data.OwnerAbility != null)
                return;
            
            _moveTransformTween.MoveTo(_transform, _startPos.anchoredPosition, 0.2f);
            _scaleTransformTween.ScaleTo(_transform, new Vector2(1f,1f), 0.2f);
        }

        private void OnDestroy()
        {
            _moveTransformTween.KillTween();
            _scaleTransformTween.KillTween();
        }
    }
}