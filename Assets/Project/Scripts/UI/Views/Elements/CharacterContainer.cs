using System;
using Entity.Characters.Data;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UI.Views.Elements
{
    public sealed class CharacterContainer : MonoBehaviour, IPointerClickHandler
    {
        [SerializeField] private Image _iconImage;
        [SerializeField] private Image _selectedImage;
        
        public event Action<CharacterData> OnClick;
        
        public CharacterData Data { get; private set; }
        
        public void OnPointerClick(PointerEventData eventData) => OnClick?.Invoke(Data);

        public void SetInfo(CharacterData data)
        {
            Data = data;

            _iconImage.sprite = data.CharacterUIConfig.Icon;
        }
        
        public void SetSelected(bool selected) => _selectedImage.gameObject.SetActive(selected);
    }
}