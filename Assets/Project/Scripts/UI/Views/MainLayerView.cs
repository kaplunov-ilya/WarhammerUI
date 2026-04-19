using System;
using System.Collections.Generic;
using UI.Views.Contract;
using UI.Views.Elements;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Views
{
    public sealed class MainLayerView : BaseView, IMainLayerView
    {
        [SerializeField] private Button _exitButton;
        [SerializeField] private List<MainTabToggle> _tabToggles;
        [SerializeField] private CharacterTabView _characterView;
        
        public ICharacterTabView CharacterView => _characterView;

        public event Action OnExitClick;

        private void Awake()
        {
            _exitButton.onClick.AddListener(Exit);
            
            foreach (var toggle in _tabToggles)
            {
                toggle.OnEvent.AddListener(value =>
                {
                    if(value)
                        SetSelectedToggle(toggle);
                });
            }
        }

        private void SetSelectedToggle(MainTabToggle toggle)
        {
            foreach (var tabToggle in _tabToggles)
            {
                if(tabToggle == toggle)
                    tabToggle.SetSelected();
                else
                    tabToggle.SetDisable();
            }
        }

        private void Exit()
        {
            OnExitClick?.Invoke();
        }

        private void OnDestroy()
        {
            _exitButton.onClick.RemoveAllListeners();
            
            foreach (var toggle in _tabToggles)
            {
                toggle.OnEvent.RemoveAllListeners();
            }
        }
    }
}