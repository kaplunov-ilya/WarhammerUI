using Entity.Ability.Contract;
using Entity.Ability.Data;
using Entity.Ability.Modifications.Data;
using UnityEditor;
using UnityEngine;

namespace Entity.Ability
{
    [CreateAssetMenu(fileName = "AbilityConfig", menuName = "Game/Configs/AbilityConfig")]
    public sealed class AbilityConfig : ScriptableObject, IAbilityUIConfig
    {
        [SerializeField] private bool _changeNameAsset;
        
        [field: SerializeField] public Sprite Icon { get; private set; }
        [field: SerializeField] public string Name { get; private set; }
        
        [SerializeField] private EModificationType _allowedModificationTypes;
        
        private void OnValidate()
        {
            if(!_changeNameAsset)
                return;
            
            _changeNameAsset = false;
            
#if UNITY_EDITOR
            string path = AssetDatabase.GetAssetPath(this);
            string pathIcon = AssetDatabase.GetAssetPath(Icon);

            if (!string.IsNullOrEmpty(path))
            {
                string newName =$"{Name}_AbilityConfig";;
                AssetDatabase.RenameAsset(path, newName);
            }
            
            if (!string.IsNullOrEmpty(pathIcon))
            {
                string newName =$"{Name}_Ability_Sprite";;
                AssetDatabase.RenameAsset(path, newName);
            }
#endif
        }
        
        public AbilityData GetAbility()
        {
            var data = new AbilityData();
            data.InitAbility(_allowedModificationTypes, this);
            return data;
        }
    }
}