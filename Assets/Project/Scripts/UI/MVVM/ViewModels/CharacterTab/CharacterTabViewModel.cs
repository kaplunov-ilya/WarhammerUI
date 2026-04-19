using System;
using System.Collections.Generic;
using Entity.Ability.Data;
using Entity.Ability.Modifications;
using Entity.Ability.Modifications.Data;
using Entity.Characters;
using Entity.Characters.Data;
using UI.UseCases;
using UnityEngine;

namespace UI.MVVM.ViewModels.CharacterTab
{
    public sealed class CharacterTabViewModel
    {
        private readonly AbilitiesUIConfig _abilitiesUIConfig;
        private readonly AbilityModifierUseCase _abilityModifierUseCase = new();
        
        private readonly AbilitiesController _abilitiesController;
        private readonly ModificationsController _modificationsController;

        private ModificationItemVM _draggedModification;
        private AbilityItemVM _enteredAbility;

        public event Action DataRefreshed;

        private bool IsDragging { get; set; }

        public ObservableList<CharacterItemVM> Characters { get; }
        public ObservableList<AbilityItemVM> Abilities { get; }
        public ObservableList<ModificationItemVM> Modifications { get; }

        public ObservableValue<CharacterItemVM> SelectedCharacter { get; }

        public ObservableValue<bool> DragGhostActive { get; }
        public ObservableValue<Color> DragGhostColor { get; }
        public ObservableValue<Sprite> DragGhostIcon { get; }
        public ObservableValue<Vector2> DragGhostLocalPosition { get; }

        public CharacterTabViewModel(AllCharactersConfig allCharactersConfig, AbilitiesUIConfig abilitiesUIConfig)
        {
            _abilitiesUIConfig = abilitiesUIConfig;

            Characters = new ObservableList<CharacterItemVM>();
            Abilities = new ObservableList<AbilityItemVM>();
            Modifications = new ObservableList<ModificationItemVM>();

            SelectedCharacter = new ObservableValue<CharacterItemVM>();

            DragGhostActive = new ObservableValue<bool>(false);
            DragGhostColor = new ObservableValue<Color>(default);
            DragGhostIcon = new ObservableValue<Sprite>(null);
            DragGhostLocalPosition = new ObservableValue<Vector2>(default);

            BuildCharacters(allCharactersConfig.CharacterData);
            
            _abilitiesController = new AbilitiesController(Abilities);
            _modificationsController = new ModificationsController(Modifications);

            if (Characters.Count > 0)
                SelectCharacter(Characters[0]);
        }

    #region Characters

        public void SelectCharacter(CharacterItemVM character)
        {
            if (character == null)
                return;

            if (SelectedCharacter.Value == character)
                return;

            if (SelectedCharacter.Value != null)
                SelectedCharacter.Value.IsSelected.Value = false;

            SelectedCharacter.Value = character;
            character.IsSelected.Value = true;

            BuildAbilities(character.Data.AbilityData);
            BuildModifications(character.Data.ModificationsData);
        }

        private void BuildCharacters(List<CharacterData> characters)
        {
            var list = new List<CharacterItemVM>(characters.Count);
            foreach (var character in characters)
                list.Add(new CharacterItemVM(character));

            Characters.ReplaceWith(list);
        }

    #endregion

    #region Ability

        public void OnAbilityClick(AbilityItemVM ability)
        {
            _abilityModifierUseCase.ClearAbility(ability.Data);

            RefreshDerivedStates();
            DataRefreshed?.Invoke();
        }

        public void OnAbilityEnter(AbilityItemVM ability)
        {
            _enteredAbility = ability;

            if (IsDragging)
                return;

            HighlightModificationsForAbility(ability?.Data);
        }

        public void OnAbilityExit()
        {
            _enteredAbility = null;

            if (IsDragging)
                return;

            ClearModificationHighlights();
        }

        public void StartDragFromAbility(AbilityItemVM ability)
        {
            if (IsDragging)
                return;

            if (ability?.Data?.ModificationData == null)
                return;

            ability.IsModificationVisible.Value = false;

            _draggedModification = _modificationsController.Find(ability.Data.ModificationData);
            if (_draggedModification == null)
                return;

            IsDragging = true;

            ShowDragGhost(_draggedModification.Data.Type);
            HighlightAbilitiesForModification(_draggedModification.Data);
            ClearModificationHighlights();
        }

        private void BuildAbilities(List<AbilityData> abilities)
        {
            _abilitiesController.Build(abilities);
        }

        private void HighlightAbilitiesForModification(ModificationData modification)
        {
            _abilitiesController.HighlightForModification(modification);
        }

        private void ClearAbilityHighlights()
        {
            _abilitiesController.ClearHighlights();
        }

    #endregion

    #region Modifications

        public void OnModificationEnter(ModificationItemVM modification)
        {
            if (IsDragging)
                return;

            HighlightAbilitiesForModification(modification?.Data);
        }

        public void OnModificationExit()
        {
            if (IsDragging)
                return;

            ClearAbilityHighlights();
        }

        public void StartDragFromModification(ModificationItemVM modification)
        {
            if (IsDragging)
                return;

            if (modification?.Data == null)
                return;

            if (modification.Data.OwnerAbility != null)
                return;

            _draggedModification = modification;
            IsDragging = true;

            ShowDragGhost(modification.Data.Type);
            ClearModificationHighlights();
        }

        private void BuildModifications(List<ModificationData> modifications)
        {
            _modificationsController.Build(modifications);
        }

        private void HighlightModificationsForAbility(AbilityData ability)
        {
            _modificationsController.HighlightForAbility(ability);
        }

        private void ClearModificationHighlights()
        {
            _modificationsController.ClearHighlights();
        }

    #endregion

        public void DragMove(Vector2 localPosition)
        {
            if (!IsDragging)
                return;

            DragGhostLocalPosition.Value = localPosition;
        }

        public void EndDrag()
        {
            if (!IsDragging)
                return;

            IsDragging = false;
            DragGhostActive.Value = false;

            if (_enteredAbility?.Data != null && _draggedModification?.Data != null)
                _abilityModifierUseCase.SetupModifier(_enteredAbility.Data, _draggedModification.Data);

            RefreshDerivedStates();
            DataRefreshed?.Invoke();

            _enteredAbility = null;
            _draggedModification = null;

            ClearAbilityHighlights();
            ClearModificationHighlights();
        }

        private void RefreshDerivedStates()
        {
            _abilitiesController.RefreshStates();
            _modificationsController.RefreshStates();
        }

        private void ShowDragGhost(EModificationType type)
        {
            if (_abilitiesUIConfig.ModificationsTypes.TryGetValue(type, out var info))
            {
                DragGhostColor.Value = info.Color;
                DragGhostIcon.Value = info.Icon;
            }
            else
            {
                DragGhostColor.Value = default;
                DragGhostIcon.Value = null;
            }

            DragGhostActive.Value = true;
        }
    }
}