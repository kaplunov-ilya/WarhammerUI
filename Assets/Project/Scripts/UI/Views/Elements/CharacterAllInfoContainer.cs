using System;
using DG.Tweening;
using Entity.Characters.Data;
using TMPro;
using UI.Views.Elements.Animations;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Views.Elements
{
    public sealed class CharacterAllInfoContainer : MonoBehaviour
    {
        [SerializeField] private Image _portraitImage;
        [SerializeField] private TMP_Text _nameCharacter;
        [SerializeField] private TMP_Text _hpText;
        [SerializeField] private TMP_Text _armorText;

        [SerializeField] private RectTransform _rectTransformList;

        [field: SerializeField] public RectTransform[] StartPointsPart1 { get; private set; }
        [field: SerializeField] public RectTransform[] StartPointsPart2 { get; private set; }
        [field: SerializeField] public RectTransform[] ExitPoints { get; private set; }


        private readonly MoveToPathTween _moveToPathTween = new();

        private bool _isOpened;
        private bool _isPlayingCloseAnim;

        private event Action OnComplete;

        private Tween _currentTween;

        private CharacterData _data;

        public void SetInfo(CharacterData data)
        {
            _data = data;
            PlayAnim();
        }

        private void PlayAnim()
        {
            UnSubscribeStartPoints();
            OnComplete -= EndClose;
            
            if (_isOpened) 
                StartClosePoints();
            else 
                StartOpenPoints();
        }

        private void StartClosePoints()
        {
            if (_isPlayingCloseAnim) 
                return;
            
            _isPlayingCloseAnim = true;
            
            OnComplete -= EndClose;
            OnComplete += EndClose;
            
            _moveToPathTween.MoveThroughPoints(_rectTransformList, ExitPoints, 0.3f, OnComplete);
        }

        private void EndClose()
        {
            OnComplete -= EndClose;
            
            _isOpened = false;
            _isPlayingCloseAnim = false;
            StartOpenPoints();
        }

        private void StartOpenPoints()
        {
            UnSubscribeStartPoints();
            
            _portraitImage.sprite = _data.CharacterUIConfig.Portrait;
            _hpText.text = $"{_data.MaxHealth}/{_data.MaxHealth}";
            _armorText.text = $"{_data.MaxArmor}/{_data.MaxArmor}";
            _isOpened = true;
            
            StartFirstStep();
        }

        private void StartFirstStep()
        {
            UnSubscribeStartPoints();
            
            OnComplete += StartSecondeStep;
            
            _moveToPathTween.MoveThroughPoints(_rectTransformList, StartPointsPart1, 0.2f, OnComplete);
        }

        private void StartSecondeStep()
        {
            UnSubscribeStartPoints();
            
            OnComplete += FinalOpenAnim;
            
            _nameCharacter.text = _data.CharacterUIConfig.Name;
            _moveToPathTween.MoveThroughPoints(_rectTransformList, StartPointsPart2, 0.1f, OnComplete);
        }

        private void FinalOpenAnim()
        {
            UnSubscribeStartPoints();
        }

        private void UnSubscribeStartPoints()
        {
            OnComplete -= FinalOpenAnim;
            OnComplete -= StartSecondeStep;
        }

        private void OnDestroy()
        {
            _moveToPathTween.Kill();
            UnSubscribeStartPoints();
            OnComplete -= EndClose;
        }
    }
}