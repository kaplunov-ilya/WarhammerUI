using UI.Views.Contract;
using UI.Views.Elements;
using UnityEngine;

namespace UI.Views
{
    public sealed class CharacterTabView : BaseView, ICharacterTabView
    {
        [field: SerializeField] public DragAndDropContainer DragAndDropContainer { get; private set; }
        [field: SerializeField] public Transform AbilityParent { get; private set; }
        [field: SerializeField] public Transform ModificationParent { get; private set; }
        [field: SerializeField] public Transform CharacterParent { get; private set; }
        
        [field: SerializeField] public CharacterContainer CharacterContainerPrefab { get; private set; }
        [field: SerializeField] public ModificationContainer ModificationContainerPrefab { get; private set; }
        [field: SerializeField] public AbilityContainer AbilityContainerPrefab { get; private set; }
        [field: SerializeField] public CharacterAllInfoContainer CharacterInfoContainer { get; private set; }
    }
}