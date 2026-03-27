using UnityEngine;
using System;
using UniRx;

namespace Lessons.Architecture.PM
{
    public interface ICharacterPopupViewModel : IDisposable
    {
        IReadOnlyReactiveProperty<string> Name { get; }
        IReadOnlyReactiveProperty<string> Description { get; }
        IReadOnlyReactiveProperty<Sprite> Icon { get; }
        ICharacterInfoViewModel CharacterInfoViewModel { get; }
        IStatsListViewModel StatsListViewModel { get; }
    }
}