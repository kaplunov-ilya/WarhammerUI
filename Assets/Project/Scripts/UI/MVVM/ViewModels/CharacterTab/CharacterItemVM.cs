using Entity.Characters.Data;

namespace UI.MVVM.ViewModels.CharacterTab
{
    public sealed class CharacterItemVM
    {
        public CharacterItemVM(CharacterData data)
        {
            Data = data;
        }

        public CharacterData Data { get; }

        public ObservableValue<bool> IsSelected { get; } = new(false);
    }
}

