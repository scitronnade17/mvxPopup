using System;
using UniRx;

namespace Lessons.Architecture.PM
{
    public sealed class CharacterInfoViewModel : ICharacterInfoViewModel
    {
        public IReadOnlyReactiveProperty<int> CurrentLevel { get; }
        public IReadOnlyReactiveProperty<int> CurrentExperience { get; }
        public IReadOnlyReactiveProperty<int> RequiredExperience { get; }
        public IReadOnlyReactiveProperty<float> ExperienceFillAmount { get; }
        public IReadOnlyReactiveProperty<bool> CanLevelUp { get; }
        public IReadOnlyReactiveProperty<string> LevelText { get; }
        public IReadOnlyReactiveProperty<string> ExperienceText { get; }

        private readonly PlayerLevel playerLevel;
        private readonly CompositeDisposable disposables = new();

        public CharacterInfoViewModel(PlayerLevel playerLevel)
        {
            this.playerLevel = playerLevel;
            
            CurrentLevel = playerLevel.CurrentLevel;
            CurrentExperience = playerLevel.CurrentExperience;
            
            RequiredExperience = CurrentLevel
                .Select(level => 100 * (level + 1))
                .ToReadOnlyReactiveProperty();
            
            ExperienceFillAmount = CurrentExperience
                .CombineLatest(RequiredExperience, (exp, required) => (float)exp / required)
                .ToReadOnlyReactiveProperty();
            
            CanLevelUp = CurrentExperience
                .CombineLatest(RequiredExperience, (exp, required) => exp == required)
                .ToReadOnlyReactiveProperty();
            
            LevelText = CurrentLevel
                .Select(level => $"Level: {level}")
                .ToReadOnlyReactiveProperty();
            
            ExperienceText = CurrentExperience
                .CombineLatest(RequiredExperience, (exp, required) => $"XP: {exp}/{required}")
                .ToReadOnlyReactiveProperty();
        }

        public void LevelUp()
        {
            playerLevel.LevelUp();
        }
        
        public void AddExperience(int amount)
        {
            playerLevel.AddExperience(amount);
        }

        public void Dispose()
        {
            disposables.Dispose();
        }
    }
}