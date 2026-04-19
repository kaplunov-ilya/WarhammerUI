using UI.Views.Elements;
using UnityEngine;

namespace UI.Views.Contract
{
    public interface ICharacterTabView
    {
        DragAndDropContainer DragAndDropContainer { get; }
        
        Transform AbilityParent { get; }
        Transform ModificationParent { get; }
        Transform CharacterParent { get; }
        
        CharacterContainer CharacterContainerPrefab { get; }
        ModificationContainer ModificationContainerPrefab { get; }
        AbilityContainer AbilityContainerPrefab { get; }
        CharacterAllInfoContainer CharacterInfoContainer { get; }
    }
}