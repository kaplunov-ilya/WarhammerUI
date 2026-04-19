using Entity.Ability.Contract;
using Entity.Ability.Modifications.Data;

namespace Entity.Ability.Data
{
    public sealed class AbilityData
    {
        public EModificationType AllowedModificationTypes { get; private set; }
        
        public IAbilityUIConfig UIConfig { get; private set; }
        public ModificationData  ModificationData { get; private set; } 
        
        public void InitAbility(EModificationType modificationType, IAbilityUIConfig  uiConfig)
        {
            AllowedModificationTypes = modificationType;
            UIConfig = uiConfig;
        }

        public void SetModification(ModificationData data)
        {
            ModificationData = data;
        }

        public void SetEmptyModification()
        {
            ModificationData = null;
        }
    }
}