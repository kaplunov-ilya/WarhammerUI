using System.Collections.Generic;
using Entity.Ability.Data;
using Entity.Ability.Modifications.Data;

namespace UI.MVVM.ViewModels.CharacterTab
{
    public sealed class ModificationsController
    {
        private readonly ObservableList<ModificationItemVM> _modifications;

        public ModificationsController(ObservableList<ModificationItemVM> modifications)
        {
            _modifications = modifications;
        }

        public void Build(List<ModificationData> modifications)
        {
            var list = new List<ModificationItemVM>(modifications.Count);

            foreach (var modification in modifications)
            {
                var vm = new ModificationItemVM(modification);
                vm.IsEnabled.Value = modification.OwnerAbility == null;
                list.Add(vm);
            }

            _modifications.ReplaceWith(list);
            ClearHighlights();
        }

        public void HighlightForAbility(AbilityData ability)
        {
            if (ability == null)
            {
                ClearHighlights();
                return;
            }

            var allowed = ability.AllowedModificationTypes;

            foreach (var modification in _modifications)
            {
                if (modification.Data.OwnerAbility != null)
                {
                    modification.IsCurrentForAbility.Value =
                        ability.ModificationData == modification.Data;

                    modification.IsHighlighted.Value = false;
                    continue;
                }

                modification.IsCurrentForAbility.Value = false;
                modification.IsHighlighted.Value =
                    (modification.Data.Type & allowed) != 0;
            }
        }

        public void ClearHighlights()
        {
            foreach (var modification in _modifications)
            {
                modification.IsCurrentForAbility.Value = false;
                modification.IsHighlighted.Value = false;
            }
        }

        public ModificationItemVM Find(ModificationData data)
        {
            if (data == null)
                return null;

            foreach (var vm in _modifications)
            {
                if (ReferenceEquals(vm.Data, data))
                    return vm;
            }

            return null;
        }

        public void RefreshStates()
        {
            foreach (var modification in _modifications)
            {
                modification.IsCurrentForAbility.Value = false;
                modification.IsEnabled.Value = modification.Data.OwnerAbility == null;
            }
        }
    }
}