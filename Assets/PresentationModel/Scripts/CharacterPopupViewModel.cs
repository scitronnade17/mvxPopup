using UniRx;
using UnityEngine;

namespace Lessons.Architecture.PM
{
    public sealed class CharacterPopupViewModel : ICharacterPopupViewModel
    {
        public IReadOnlyReactiveProperty<string> Name { get; }
        public IReadOnlyReactiveProperty<string> Description { get; }
        public IReadOnlyReactiveProperty<Sprite> Icon { get; }
        public ICharacterInfoViewModel CharacterInfoViewModel { get; }
        public IStatsListViewModel StatsListViewModel { get; }

        private readonly CharacterInfo characterInfo;
        private readonly CompositeDisposable disposables = new();

        public CharacterPopupViewModel(Character character, PlayerLevel playerLevel)
        {
            var userInfo = new UserInfo();
            userInfo.ChangeName(character.CharacterName);
            userInfo.ChangeDescription(character.Description);
            userInfo.ChangeIcon(character.Icon);

            Name = userInfo.Name;
            Description = userInfo.Description;
            Icon = userInfo.Icon;

            characterInfo = new CharacterInfo();
            foreach (var stat in character.Stats)
            {
                var characterStat = new CharacterStat();
                characterStat.ChangeValue(stat.StatName, stat.BaseValue);
                characterInfo.AddStat(characterStat);
            }

            CharacterInfoViewModel = new CharacterInfoViewModel(playerLevel);
            StatsListViewModel = new StatsListViewModel(characterInfo);
            playerLevel.OnLevelUp
                .Subscribe(_ => OnLevelUp())
                .AddTo(disposables);
        }

        private void OnLevelUp()
        {
            foreach (var stat in characterInfo.GetStats())
            {
                stat.ChangeValue(stat.Name.Value, stat.Value.Value + 1);
            }
        }

        public void AddExperience(int amount)
        {
            CharacterInfoViewModel.AddExperience(amount);
        }

        public void Dispose()
        {
            disposables.Dispose();
            CharacterInfoViewModel?.Dispose();
            StatsListViewModel?.Dispose();
        }
    }
}