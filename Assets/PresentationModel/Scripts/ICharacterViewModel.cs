using UnityEngine;
using System;
using UniRx;

namespace Lessons.Architecture.PM
{
    public interface ICharacterViewModel
    {
        IReadOnlyReactiveProperty<string> Name { get; }
        IReadOnlyReactiveProperty<string> Description { get; }
        IReadOnlyReactiveProperty<Sprite> Icon { get; }
        IReadOnlyReactiveProperty<int> CurrentLevel { get; }
        IReadOnlyReactiveProperty<int> CurrentExperience { get; }
        IReadOnlyReactiveProperty<int> RequiredExperience { get; }
        IObservable<CharacterStat[]> Stats { get; }

        void LevelUp();
        void Dispose();
    }
}