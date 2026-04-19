using System.Collections.Generic;
using Entity.Characters.Data;
using UnityEngine;

namespace Entity.Characters
{
    [CreateAssetMenu(fileName = "AllCharactersConfig", menuName = "Game/Configs/AllCharactersConfig")]
    public sealed class AllCharactersConfig : ScriptableObject
    {
        [field: SerializeField] public List<CharacterConfig> CharacterConfigs { get; private set; }
        public List<CharacterData> CharacterData { get; private set; }

        public void Init()
        {
            CharacterData = new(CharacterConfigs.Count);
            foreach (var characterConfig in CharacterConfigs)
            {
                CharacterData.Add(characterConfig.GetCharacter());
            }
        }
    }
}