using Entity.Ability.Data;
using Entity.Ability.Modifications.Contract;

namespace Entity.Ability.Modifications.Data
{
    public sealed class ModificationData
    {
        public IModificationUIConfig UIConfig { get; private set; }
        public EModificationType Type { get; private set; }
        public AbilityData OwnerAbility {get; private set;}

        public void InitModification(EModificationType type, IModificationUIConfig  uiConfig)
        {
            Type = type;
            UIConfig = uiConfig;
        }

        public void SetOwnerAbility(AbilityData ability)
        {
            OwnerAbility = ability;
        }

        public void SetEmptyAbility()
        {
            OwnerAbility = null;
        }
    }
}