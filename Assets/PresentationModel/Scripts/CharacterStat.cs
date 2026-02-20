using System;
using UniRx;
using UnityEngine;

namespace Lessons.Architecture.PM
{
    public sealed class CharacterStat
    {
        public IReactiveProperty<string> Name { get; } = new ReactiveProperty<string>();
        public IReactiveProperty<int> Value = new ReactiveProperty<int>();

        public void ChangeValue(string name, int value)
        {
            this.Name.Value = name;
            this.Value.Value = value;
        }
    }
}