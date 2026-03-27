using UnityEngine;
using System;
using UniRx;

namespace Lessons.Architecture.PM
{
    public interface IStatsListViewModel : IDisposable
    {
        IObservable<IStatItemViewModel[]> Stats { get; }
    }

    public interface IStatItemViewModel : IDisposable
    {
        IReadOnlyReactiveProperty<string> StatText { get; }
    }
}