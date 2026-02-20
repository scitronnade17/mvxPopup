using System;
using UnityEngine;

namespace Lessons.Architecture.PM
{
    [CreateAssetMenu(fileName = "NewCharacter", menuName = "Configs/Character")]
    public sealed class Character : ScriptableObject
    {
        [SerializeField] private string characterName;
        [SerializeField][TextArea] private string description;
        [SerializeField] private Sprite icon;
        [SerializeField] private CharacterStatConfig[] stats;

        public string CharacterName => characterName;
        public string Description => description;
        public Sprite Icon => icon;
        public CharacterStatConfig[] Stats => stats;
    }

    [Serializable]
    public sealed class CharacterStatConfig
    {
        [SerializeField] private string statName;
        [SerializeField] private int baseValue;

        public string StatName => statName;
        public int BaseValue => baseValue;
    }
}