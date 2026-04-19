using System;

namespace Entity.Ability.Modifications.Data
{
    [Flags]
    public enum EModificationType
    {
        Empty  = 0,

        Psyker = 1 << 0,
        Dot    = 1 << 1,
        Attack = 1 << 2,
        Buff   = 1 << 3,
        DeBuff   = 1 << 4,
    }
}