using System;
using Entity.Ability.Data;
using TMPro;
using UI.Views.Elements.Animations;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UI.Views.Elements
{
    public sealed class AbilityContainer : DragAndDropElement, IPointerClickHandler
    {
        [SerializeField] private Image _selectionImage;
        [SerializeField] private Image _abilityIconImage;
        [SerializeField] private Image _modificationTypeBackgroundImage;
        [SerializeField] private Image _modificationTypeImage;
      
        [SerializeField] private TMP_Text _nameAbility;
        
        [Header("Animations")]
        [SerializeField] private RectTransform _transformModification;
        [SerializeField] private RectTransform _transformBase;
        
        private readonly ScaleTransformTween _scaleTransformTween = new();

        private event Action<AbilityData> Enter;
        
        private event Action<AbilityData> OnClick;
        
        public AbilityData Data { get; private set; }
        
        public void SetEnterAction(Action<AbilityData> enterAction, Action<AbilityData> clickAction)
        {
            Enter = enterAction;
            OnClick = clickAction;
        }

        public void SetInfo(AbilityData data, Color color, Sprite typeIcon)
        {
            Data = data;
            
            _modificationTypeBackgroundImage.color = color;
            _modificationTypeImage.sprite = typeIcon;
            
            _abilityIconImage.sprite = data.UIConfig.Icon;

            _nameAbility.text = data.UIConfig.Name;

            _modificationTypeImage.gameObject.SetActive(typeIcon != null);
            _modificationTypeBackgroundImage.gameObject.SetActive(typeIcon != null);
        }
        
        public void SetSelection(bool selected)
        {
            _scaleTransformTween.ScaleTo(_transformBase,
                                         selected ? new Vector2(1.03f, 1.03f) : new Vector2(1f, 1f), 
                                         0.2f);

            _selectionImage?.gameObject.SetActive(selected);
        }

        public void SetVisibleModification(bool visible)
        {
            _modificationTypeBackgroundImage.gameObject.SetActive(visible);
            _modificationTypeImage.gameObject.SetActive(visible);
        }

        public override void OnPointerEnter(PointerEventData eventData)
        {
            Enter?.Invoke(Data);
            
            if(Data.ModificationData == null)
                return;
            
            _scaleTransformTween.ScaleTo(_transformModification, new Vector2(1.1f,1.1f), 0.2f);
        }

        public override void OnPointerExit(PointerEventData eventData)
        {
            base.OnPointerExit(eventData);
            
            if(Data.ModificationData == null)
                return;
            
            _scaleTransformTween.ScaleTo(_transformModification, new Vector2(1f,1f), 0.2f);
            
        }

        public void OnPointerClick(PointerEventData eventData) => OnClick?.Invoke(Data);
        
        private void OnDestroy()
        {
            _scaleTransformTween.KillTween();
        }
    }
}