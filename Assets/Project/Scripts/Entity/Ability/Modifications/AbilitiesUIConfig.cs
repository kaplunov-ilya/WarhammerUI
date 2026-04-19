using System;
using System.Collections.Generic;
using UnityEngine;
using Entity.Ability.Modifications.Data;

namespace Entity.Ability.Modifications
{
    [CreateAssetMenu(fileName = "AbilitiesUIConfig", menuName = "Game/Configs/AbilitiesUIConfig")]
    public sealed class AbilitiesUIConfig : ScriptableObject
    {
        [SerializeField] private List<ModificationsTypesInfo> _modificationsTypes;
        [field: SerializeField] public ModificationsTypesInfo DefaultModificationsTypes { get; private set; }
        
        public Dictionary<EModificationType, ModificationsTypesInfo> ModificationsTypes { get; private set; } = new();

        public void Init()
        {
            foreach (var modificationsType in _modificationsTypes)
            {
                ModificationsTypes.TryAdd(modificationsType.Type, modificationsType);
            }
        }
    }

    [Serializable]
    public sealed class ModificationsTypesInfo
    {
        [field: SerializeField] public EModificationType Type { get; private set; }
        [field: SerializeField] public Color Color { get; private set; }
        [field: SerializeField] public Sprite Icon { get; private set; }
        [field: SerializeField] public string NameType { get; private set; }
    }
}