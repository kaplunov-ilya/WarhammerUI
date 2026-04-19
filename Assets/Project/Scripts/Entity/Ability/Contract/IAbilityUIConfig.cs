using UnityEngine;

namespace Entity.Ability.Contract
{
    public interface IAbilityUIConfig
    {
        Sprite Icon { get; }
        string Name { get; }
    }
}