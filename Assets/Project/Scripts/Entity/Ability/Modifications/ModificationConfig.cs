using UnityEngine;
using Entity.Ability.Modifications.Contract;
using Entity.Ability.Modifications.Data;
using UnityEditor;

namespace Entity.Ability.Modifications
{
    [CreateAssetMenu(fileName = "ModificationConfig", menuName = "Game/Configs/Modification Config")]
    public sealed class ModificationConfig : ScriptableObject, IModificationUIConfig
    {
        [SerializeField] private bool _changeNameAsset;


        [field: SerializeField] public string Name { get; private set; }
        [SerializeField] private EModificationType _modificationType;


        private void OnValidate()
        {
            if(!_changeNameAsset)
                return;
            
            _changeNameAsset = false;

#if UNITY_EDITOR
            string path = AssetDatabase.GetAssetPath(this);

            if (!string.IsNullOrEmpty(path))
            {
                string newName = $"{Name}_{_modificationType}_ModificationConfig";
                AssetDatabase.RenameAsset(path, newName);
            }
#endif
        }

        public ModificationData GetModification()
        {
            var data = new ModificationData();
            data.InitModification(_modificationType, this);
            return data;
        }
    }
}