using UnityEngine;

namespace Entity.Characters.Contract
{
    public interface ICharacterUIConfig
    {
        Sprite Icon { get; }
        Sprite Portrait { get; }
        string Name { get; }
    }
}