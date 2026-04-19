using Entity.Ability.Modifications;
using Entity.Characters;
using UI.MVVM.Binding;
using UI.MVVM.ViewModels.CharacterTab;
using UI.MVVM.ViewModels.MainLayer;
using UI.Views;
using UnityEngine;

namespace Core
{
    public sealed class EntryPoint : MonoBehaviour
    {
        [SerializeField] private MainLayerView _mainLayerView;
        [SerializeField] private AllCharactersConfig _allCharactersConfig;
        [SerializeField] private AbilitiesUIConfig _abilitiesUIConfig;

        private MainLayerViewModel _mainLayerViewModel;
        private MainLayerBinder _mainLayerBinder;

        private CharacterTabViewModel _characterTabViewModel;
        private CharacterTabBinder _characterTabBinder;

        private void Start()
        {
            _abilitiesUIConfig.Init();
            _allCharactersConfig.Init();
            
            _mainLayerViewModel = new MainLayerViewModel();
            _mainLayerBinder = new MainLayerBinder(_mainLayerView, _mainLayerViewModel);

            _characterTabViewModel = new CharacterTabViewModel(_allCharactersConfig, _abilitiesUIConfig);
            _characterTabBinder = new CharacterTabBinder(_mainLayerView.CharacterView, _characterTabViewModel, _abilitiesUIConfig);
        }
    }
}