using System;
using System.Collections.Generic;
using System.Linq;
using UniRx;
using UnityEngine;

namespace Lessons.Architecture.PM
{
    public sealed class CharacterViewModel: ICharacterViewModel
    {
        private readonly UserInfo userInfo;
        private readonly CharacterInfo characterInfo;
        private readonly PlayerLevel playerLevel;
        public PlayerLevel PlayerLevel => playerLevel;

        public IReadOnlyReactiveProperty<string> Name { get; }
        public IReadOnlyReactiveProperty<string> Description { get; }
        public IReadOnlyReactiveProperty<Sprite> Icon { get; }
        public IReadOnlyReactiveProperty<int> CurrentLevel { get; }
        public IReadOnlyReactiveProperty<int> CurrentExperience { get; }
        public IReadOnlyReactiveProperty<int> RequiredExperience { get; }
        public IObservable<CharacterStat[]> Stats { get; }

        private readonly CompositeDisposable disposables = new();

        public CharacterViewModel(Character character)
        {
            userInfo = new UserInfo();
            characterInfo = new CharacterInfo();
            playerLevel = new PlayerLevel();

            userInfo.ChangeName(character.CharacterName);
            userInfo.ChangeDescription(character.Description);
            userInfo.ChangeIcon(character.Icon);

            foreach (var stat in character.Stats)
            {
                var characterStat = new CharacterStat();
                characterStat.ChangeValue(stat.StatName, stat.BaseValue);
                characterInfo.AddStat(characterStat);
            }

            Name = userInfo.Name;
            Description = userInfo.Description;
            Icon = userInfo.Icon;
            CurrentLevel = playerLevel.CurrentLevel;
            CurrentExperience = playerLevel.CurrentExperience;

            RequiredExperience = CurrentLevel
             .Select(level => 100 * (level + 1))
             .ToReadOnlyReactiveProperty();

            var statChanges = new List<IObservable<Unit>>();

            var collectionChanges = characterInfo.OnStatAddedAsObservable()
                .Select(_ => Unit.Default)
                .Merge(characterInfo.OnStatRemovedAsObservable().Select(_ => Unit.Default));

            statChanges.Add(collectionChanges);

            foreach (var stat in characterInfo.Stats)
            {
                statChanges.Add(stat.Value.Select(_ => Unit.Default));
            }

            Stats = Observable.Merge(statChanges)
                .Select(_ => characterInfo.GetStats()) 
                .StartWith(characterInfo.GetStats());
        }


        public void LevelUp()
        {
            if (!playerLevel.CanLevelUp())
                return;

            playerLevel.LevelUp();

            foreach (var stat in characterInfo.GetStats())
            {
                stat.ChangeValue(stat.Name.Value, stat.Value.Value + 1);
            }
        }

        public void Dispose()
        {
            disposables.Dispose();
        }
    }
}