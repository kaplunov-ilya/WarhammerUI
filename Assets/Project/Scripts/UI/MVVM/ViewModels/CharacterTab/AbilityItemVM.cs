using Entity.Ability.Data;

namespace UI.MVVM.ViewModels.CharacterTab
{
    public sealed class AbilityItemVM
    {
        public AbilityItemVM(AbilityData data)
        {
            Data = data;
        }

        public AbilityData Data { get; }

        public ObservableValue<bool> IsHighlighted { get; } = new(false);
        public ObservableValue<bool> IsModificationVisible { get; } = new(false);
    }
}

