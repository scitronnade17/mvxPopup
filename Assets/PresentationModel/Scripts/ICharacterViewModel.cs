using UnityEngine;
using System;

namespace Lessons.Architecture.PM
{
    public interface ICharacterViewModel
    {
        event Action<ICharacterViewModel> OnCharacterChanged;
        string Name { get; }
        string Description { get; }
        Sprite Icon { get; }
        int CurrentLevel { get; }
        int CurrentExperience { get; }
        int RequiredExperience { get; }
        void Close();
        void LevelUp();
    }
}