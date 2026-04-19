using System;
using System.Collections.Generic;
using Entity.Ability.Modifications;
using Entity.Characters.Data;
using UI.MVVM.ViewModels.CharacterTab;
using UI.Views.Contract;
using UI.Views.Elements;
using UnityEngine;
using UnityEngine.Pool;

namespace UI.MVVM.Binding
{
    public sealed class CharacterTabBinder : IDisposable
    {
        private readonly ICharacterTabView _view;
        private readonly CharacterTabViewModel _vm;
        private readonly AbilitiesUIConfig _abilitiesUIConfig;

        private readonly ObjectPool<CharacterContainer> _characterPool;
        private readonly ObjectPool<AbilityContainer> _abilityPool;
        private readonly ObjectPool<ModificationContainer> _modificationPool;

        private readonly Dictionary<CharacterItemVM, CharacterContainer> _characterMap = new();
        private readonly Dictionary<AbilityItemVM, AbilityContainer> _abilityMap = new();
        private readonly Dictionary<ModificationItemVM, ModificationContainer> _modificationMap = new();

        private readonly Dictionary<CharacterItemVM, Action<CharacterData>> _characterClickHandlers = new();

        public CharacterTabBinder(ICharacterTabView view, CharacterTabViewModel vm, AbilitiesUIConfig abilitiesUIConfig)
        {
            _view = view;
            _vm = vm;
            _abilitiesUIConfig = abilitiesUIConfig;

            _characterPool = CreatePool(_view.CharacterContainerPrefab, _view.CharacterParent, 6);
            _abilityPool = CreatePool(_view.AbilityContainerPrefab, _view.AbilityParent, 16);
            _modificationPool = CreatePool(_view.ModificationContainerPrefab, _view.ModificationParent, 16);

            _vm.Characters.Reset += RebuildCharacters;
            _vm.Abilities.Reset += RebuildAbilities;
            _vm.Modifications.Reset += RebuildModifications;

            _vm.SelectedCharacter.Changed += OnSelectedCharacterChanged;
            _vm.DataRefreshed += OnDataRefreshed;

            _vm.DragGhostActive.Changed += active => _view.DragAndDropContainer.gameObject.SetActive(active);
            _vm.DragGhostColor.Changed += _ => UpdateDragGhostSprites();
            _vm.DragGhostIcon.Changed += _ => UpdateDragGhostSprites();
            _vm.DragGhostLocalPosition.Changed += pos => _view.DragAndDropContainer.Rect.anchoredPosition = pos;

            RebuildCharacters();
            RebuildAbilities();
            RebuildModifications();

            _view.DragAndDropContainer.gameObject.SetActive(_vm.DragGhostActive.Value);
            UpdateDragGhostSprites();
            OnSelectedCharacterChanged(_vm.SelectedCharacter.Value);
        }

        public void Dispose()
        {
            _vm.Characters.Reset -= RebuildCharacters;
            _vm.Abilities.Reset -= RebuildAbilities;
            _vm.Modifications.Reset -= RebuildModifications;
            _vm.SelectedCharacter.Changed -= OnSelectedCharacterChanged;
            _vm.DataRefreshed -= OnDataRefreshed;

            ReleaseAllCharacters();
            ReleaseAllAbilities();
            ReleaseAllModifications();

            _characterPool?.Dispose();
            _abilityPool?.Dispose();
            _modificationPool?.Dispose();
        }

        private void OnDataRefreshed()
        {
            RefreshAbilityVisuals();
            RefreshModificationVisuals();
        }

        private void OnSelectedCharacterChanged(CharacterItemVM selected)
        {
            if (selected?.Data != null)
                _view.CharacterInfoContainer.SetInfo(selected.Data);
        }

        private void UpdateDragGhostSprites()
        {
            _view.DragAndDropContainer.SetSprites(_vm.DragGhostColor.Value, _vm.DragGhostIcon.Value);
        }
        
        private void RebuildCharacters()
        {
            ReleaseAllCharacters();

            foreach (var item in _vm.Characters)
            {
                var container = _characterPool.Get();
                container.gameObject.SetActive(true);
                container.SetInfo(item.Data);

                Action<CharacterData> onClick = _ => _vm.SelectCharacter(item);
                _characterClickHandlers[item] = onClick;
                container.OnClick += onClick;

                item.IsSelected.Changed += selected => container.SetSelected(selected);
                container.SetSelected(item.IsSelected.Value);

                _characterMap[item] = container;
            }
        }

        private void RebuildAbilities()
        {
            ReleaseAllAbilities();

            foreach (var item in _vm.Abilities)
            {
                var container = _abilityPool.Get();
                container.gameObject.SetActive(true);

                container.SetInfo(
                    item.Data,
                    color: default,
                    typeIcon: null
                    );

                container.SetActions(
                    start: (_, __) => _vm.StartDragFromAbility(item),
                    drag: eventData => _vm.DragMove(ToLocalPoint(eventData)),
                    endDrag: _vm.EndDrag,
                    end: _vm.OnAbilityExit
                    );

                container.SetEnterAction(_ => _vm.OnAbilityEnter(item), _ => _vm.OnAbilityClick(item));

                item.IsHighlighted.Changed += selected => container.SetSelection(selected);
                item.IsModificationVisible.Changed += visible => container.SetVisibleModification(visible);
                
                container.SetSelection(item.IsHighlighted.Value);
                
                container.transform.SetAsLastSibling();

                _abilityMap[item] = container;
            }

            RefreshAbilityVisuals();
        }

        private void RebuildModifications()
        {
            ReleaseAllModifications();

            foreach (var item in _vm.Modifications)
            {
                var container = _modificationPool.Get();
                container.gameObject.SetActive(true);

                container.SetActions(
                    start: (_, __) => _vm.StartDragFromModification(item),
                    drag: eventData => _vm.DragMove(ToLocalPoint(eventData)),
                    endDrag: _vm.EndDrag,
                    end: _vm.OnModificationExit
                    );

                container.SetEnterAction(_ => _vm.OnModificationEnter(item));

                item.IsEnabled.Changed += enabled => container.SetEnableState(enabled);
                item.IsHighlighted.Changed += highlighted => container.SetSelection(highlighted);
                item.IsCurrentForAbility.Changed += current => container.SetCurrentModification(current);

                container.SetEnableState(item.IsEnabled.Value);
                container.SetSelection(item.IsHighlighted.Value);
                
                container.transform.SetAsLastSibling();
                
                _modificationMap[item] = container;
            }

            RefreshModificationVisuals();
        }

        private void RefreshAbilityVisuals()
        {
            foreach (var pair in _abilityMap)
            {
                var item = pair.Key;
                var container = pair.Value;

                Color color = default;
                Sprite icon = null;

                var modif = item.Data.ModificationData;
                if (modif != null && _abilitiesUIConfig.ModificationsTypes.TryGetValue(modif.Type, out var info))
                {
                    color = info.Color;
                    icon = info.Icon;
                }

                container.SetInfo(item.Data, color, icon);
                pair.Key.IsModificationVisible.Value = container.Data.ModificationData != null;
            }
        }

        private void RefreshModificationVisuals()
        {
            foreach (var pair in _modificationMap)
            {
                var item = pair.Key;
                var container = pair.Value;

                Color color = default;
                Sprite icon = null;
                string nameType = null;

                if (_abilitiesUIConfig.ModificationsTypes.TryGetValue(item.Data.Type, out var info))
                {
                    color = info.Color;
                    icon = info.Icon;
                    nameType = info.NameType;
                }
                
                container.SetInfo(item.Data, iconType: icon, color: color, nameTypeModification: nameType);
            }
        }

        private void ReleaseAllCharacters()
        {
            foreach (var pair in _characterMap)
            {
                var item = pair.Key;
                var container = pair.Value;

                item.IsSelected.Changed -= container.SetSelected;
                if (_characterClickHandlers.TryGetValue(item, out var onClick))
                    container.OnClick -= onClick;

                if(container)
                    _characterPool.Release(container);
            }

            _characterMap.Clear();
            _characterClickHandlers.Clear();
        }

        private void ReleaseAllAbilities()
        {
            foreach (var pair in _abilityMap)
            {
                var item = pair.Key;
                var container = pair.Value;

                item.IsHighlighted.Changed -= container.SetSelection;
                item.IsModificationVisible.Changed -= container.SetVisibleModification;
                
                if(container)
                    _abilityPool.Release(container);
            }

            _abilityMap.Clear();
        }

        private void ReleaseAllModifications()
        {
            foreach (var pair in _modificationMap)
            {
                var item = pair.Key;
                var container = pair.Value;

                item.IsEnabled.Changed -= container.SetEnableState;
                item.IsHighlighted.Changed -= container.SetSelection;
                item.IsCurrentForAbility.Changed -= container.SetCurrentModification;
                
                if(container)
                    _modificationPool.Release(container);
            }

            _modificationMap.Clear();
        }
        
        private Vector2 ToLocalPoint(UnityEngine.EventSystems.PointerEventData eventData)
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                _view.DragAndDropContainer.Rect.parent as RectTransform,
                eventData.position,
                eventData.pressEventCamera,
                out var localPoint
                );

            return localPoint;
        }

        private static ObjectPool<T> CreatePool<T>(T prefabObject, Transform parent, int defaultCapacity) where T : MonoBehaviour
        {
            return new ObjectPool<T>(
                createFunc: () => UnityEngine.Object.Instantiate(prefabObject, parent),
                actionOnRelease: prefab => prefab.gameObject.SetActive(false),
                actionOnDestroy: prefab => UnityEngine.Object.Destroy(prefab.gameObject),
                defaultCapacity: defaultCapacity,
                maxSize: 100
            );
        }
    }
}

