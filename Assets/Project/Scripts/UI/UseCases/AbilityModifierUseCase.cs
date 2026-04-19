using Entity.Ability.Data;
using Entity.Ability.Modifications.Data;

namespace UI.UseCases
{
    public sealed class AbilityModifierUseCase
    {
        public void SetupModifier(AbilityData abilityData, ModificationData modificationData)
        {
            if((abilityData.AllowedModificationTypes & modificationData.Type) == 0)
                return;

            modificationData.OwnerAbility?.SetEmptyModification();
            
            abilityData.ModificationData?.SetEmptyAbility();
            abilityData.SetModification(modificationData);
            
            modificationData.SetOwnerAbility(abilityData);
        }

        public void ClearAbility(AbilityData abilityData)
        {
            if(abilityData.ModificationData == null)
                return;
            
            abilityData.ModificationData?.SetEmptyAbility();
            abilityData.SetEmptyModification();
        }
    }
}