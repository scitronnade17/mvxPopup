using System;
using UniRx;

namespace Lessons.Architecture.PM
{
    public interface ICharacterInfoViewModel : IDisposable
    {
        IReadOnlyReactiveProperty<int> CurrentLevel { get; }
        IReadOnlyReactiveProperty<int> CurrentExperience { get; }
        IReadOnlyReactiveProperty<int> RequiredExperience { get; }
        IReadOnlyReactiveProperty<float> ExperienceFillAmount { get; }
        IReadOnlyReactiveProperty<bool> CanLevelUp { get; }
        IReadOnlyReactiveProperty<string> LevelText { get; }
        IReadOnlyReactiveProperty<string> ExperienceText { get; }

        void LevelUp();
        void AddExperience(int amount);
    }
}