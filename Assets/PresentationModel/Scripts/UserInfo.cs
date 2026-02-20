using System;
using UnityEngine;
using UniRx;

namespace Lessons.Architecture.PM
{
    public sealed class UserInfo
    {
        public IReactiveProperty<string> Name { get; private set; } = new ReactiveProperty<string>();
        public IReactiveProperty<string> Description { get; } = new ReactiveProperty<string>();
        public IReactiveProperty<Sprite> Icon { get; } = new ReactiveProperty<Sprite>();

        public void ChangeName(string name) => Name.Value = name;
        public void ChangeDescription(string description) => Description.Value = description;
        public void ChangeIcon(Sprite icon) => Icon.Value = icon;
    }
}