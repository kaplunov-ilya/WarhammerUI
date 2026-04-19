using System.Collections.Generic;
using System.Linq;
using Entity.Ability;
using Entity.Ability.Data;
using Entity.Ability.Modifications;
using Entity.Ability.Modifications.Data;
using Entity.Characters.Contract;
using Entity.Characters.Data;
using UnityEditor;
using UnityEngine;

namespace Entity.Characters
{
    [CreateAssetMenu(fileName = "CharacterConfig", menuName = "Game/Configs/CharacterConfig")]
    public sealed class CharacterConfig : ScriptableObject, ICharacterUIConfig
    {
        [SerializeField] private bool _changeNameAsset;
        
        [field: SerializeField] public Sprite Icon { get; private set; }
        [field: SerializeField] public Sprite Portrait { get; private set; }
        [field: SerializeField] public string Name { get; private set; }
        
        [field: SerializeField] public int MaxHealth { get; private set; }
        [field: SerializeField] public int MaxArmor { get; private set; }
        
        [field: SerializeField] public List<ModificationConfig> ModificationConfigs { get; private set; }
        [field: SerializeField] public List<AbilityConfig> AbilityConfigs { get; private set; }
        
        public CharacterData GetCharacter()
        {
            var data = new CharacterData();
            var ability = new List<AbilityData>(AbilityConfigs.Count);
            var modifications = new List<ModificationData>(ModificationConfigs.Count);

            foreach (var modificationConfig in ModificationConfigs)
            {
                modifications.Add(modificationConfig.GetModification());
            }
            
            foreach (var abilityConfig in AbilityConfigs)
            {
                ability.Add(abilityConfig.GetAbility());
            }
            
            data.InitCharacter(MaxHealth, MaxArmor, ability, modifications, this);
            return data;
        }
        
        private void OnValidate()
        {
#if UNITY_EDITOR     
            if (AbilityConfigs.Count > 16)
            {
                Debug.Log("AbilityConfigs.Count is MAX");
                AbilityConfigs = AbilityConfigs.Take(16).ToList();
            }
            
            if(!_changeNameAsset)
                return;
            
            _changeNameAsset = false;
            
            string path = AssetDatabase.GetAssetPath(this);

            if (!string.IsNullOrEmpty(path))
            {
                string newName =$"{Name}_CharacterConfig";
                AssetDatabase.RenameAsset(path, newName);
            }
#endif
        }
    }
}