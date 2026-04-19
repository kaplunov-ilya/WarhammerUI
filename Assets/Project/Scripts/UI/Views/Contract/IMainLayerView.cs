using System;

namespace UI.Views.Contract
{
    public interface IMainLayerView
    {
        public event Action OnExitClick;
        ICharacterTabView CharacterView { get; }
    }
}