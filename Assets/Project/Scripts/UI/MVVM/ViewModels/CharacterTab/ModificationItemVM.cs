using Entity.Ability.Modifications.Data;
using UI.MVVM;

namespace UI.MVVM.ViewModels.CharacterTab
{
    public sealed class ModificationItemVM
    {
        public ModificationItemVM(ModificationData data)
        {
            Data = data;
        }

        public ModificationData Data { get; }

        public ObservableValue<bool> IsEnabled { get; } = new(true);
        public ObservableValue<bool> IsHighlighted { get; } = new(false);
        public ObservableValue<bool> IsCurrentForAbility { get; } = new(false);
    }
}

