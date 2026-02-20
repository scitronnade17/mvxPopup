using System;
using UnityEngine;

namespace Lessons.Architecture.PM
{
    public sealed class CharacterViewModel: ICharacterViewModel
    {
        public event Action<ICharacterViewModel> OnCharacterChanged;

        private UserInfo userInfo;
        private CharacterInfo characterInfo;
        private PlayerLevel playerLevel;

        public PlayerLevel PlayerLevel => playerLevel;

        public string Name => userInfo.Name;
        public string Description => userInfo.Description;
        public Sprite Icon => userInfo.Icon;
        public int CurrentLevel => playerLevel.CurrentLevel;
        public int CurrentExperience => playerLevel.CurrentExperience;
        public int RequiredExperience => playerLevel.RequiredExperience;
        public CharacterStat[] Stats => characterInfo.GetStats();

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

            userInfo.OnNameChanged += _ => OnModelChanged();
            userInfo.OnDescriptionChanged += _ => OnModelChanged();
            userInfo.OnIconChanged += _ => OnModelChanged();
            playerLevel.OnLevelUp += () => OnModelChanged();
            playerLevel.OnExperienceChanged += _ => OnModelChanged();

            foreach (var stat in characterInfo.GetStats())
            {
                stat.OnValueChanged += _ => OnModelChanged();
            }
        }

        private void OnModelChanged()
        {
            OnCharacterChanged?.Invoke(this);
        }

        public void Close()
        {
            UnsubscribeFromEvents();
        }

        ~CharacterViewModel()
        {
            UnsubscribeFromEvents();
        }

        private void UnsubscribeFromEvents()
        {
            userInfo.OnNameChanged -= _ => OnModelChanged();
            userInfo.OnDescriptionChanged -= _ => OnModelChanged();
            userInfo.OnIconChanged -= _ => OnModelChanged();
            playerLevel.OnLevelUp -= () => OnModelChanged();
            playerLevel.OnExperienceChanged -= _ => OnModelChanged();

            foreach (var stat in characterInfo.GetStats())
            {
                stat.OnValueChanged -= _ => OnModelChanged();
            }
        }

        public void LevelUp()
        {
            if (!playerLevel.CanLevelUp())
                return;

            playerLevel.LevelUp();

            foreach (var stat in characterInfo.GetStats())
            {
                stat.ChangeValue(stat.Name, stat.Value + 1);
            }
        }
    }
}