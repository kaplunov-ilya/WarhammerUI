using System.Collections.Generic;
using Entity.Ability.Data;
using Entity.Ability.Modifications.Data;
using Entity.Characters.Contract;

namespace Entity.Characters.Data
{
    public sealed class CharacterData
    {
        public ICharacterUIConfig  CharacterUIConfig { get; private set; }
        
        public List<AbilityData> AbilityData { get; private set; }
        public List<ModificationData> ModificationsData { get; private set; }
        
        public int MaxHealth { get; private set; }
        public int MaxArmor { get; private set; }

        public void InitCharacter(int maxHealth, 
                                  int maxArmor, 
                                  List<AbilityData> ability,
                                  List<ModificationData> modifications, 
                                  ICharacterUIConfig characterUIConfig)
        {
            MaxHealth  = maxHealth;
            MaxArmor = maxArmor;
            
            AbilityData = ability;
            ModificationsData = modifications;
            
            CharacterUIConfig = characterUIConfig;
        }
    }
}