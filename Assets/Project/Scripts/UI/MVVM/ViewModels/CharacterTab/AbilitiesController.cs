using System.Collections.Generic;
using Entity.Ability.Data;
using Entity.Ability.Modifications.Data;

namespace UI.MVVM.ViewModels.CharacterTab
{
    public sealed class AbilitiesController
    {
        private readonly ObservableList<AbilityItemVM> _abilities;

        public AbilitiesController(ObservableList<AbilityItemVM> abilities)
        {
            _abilities = abilities;
        }

        public void Build(List<AbilityData> abilities)
        {
            var list = new List<AbilityItemVM>(abilities.Count);
            foreach (var ability in abilities)
                list.Add(new AbilityItemVM(ability));

            _abilities.ReplaceWith(list);
            ClearHighlights();
        }

        public void HighlightForModification(ModificationData modification)
        {
            if (modification == null)
            {
                ClearHighlights();
                return;
            }

            var type = modification.Type;

            foreach (var ability in _abilities)
                ability.IsHighlighted.Value = (ability.Data.AllowedModificationTypes & type) != 0;
        }

        public void ClearHighlights()
        {
            foreach (var ability in _abilities)
                ability.IsHighlighted.Value = false;
        }

        public void RefreshStates()
        {
            foreach (var ability in _abilities)
                ability.IsModificationVisible.Value = ability.Data.ModificationData != null;
        }
    }
}