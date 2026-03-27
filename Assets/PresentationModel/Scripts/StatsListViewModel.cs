using System;
using System.Collections.Generic;
using System.Linq;
using UniRx;

namespace Lessons.Architecture.PM
{
    public sealed class StatsListViewModel : IStatsListViewModel
    {
        public IObservable<IStatItemViewModel[]> Stats { get; }

        private readonly CharacterInfo characterInfo;
        private readonly CompositeDisposable disposables = new();
        private readonly Dictionary<CharacterStat, StatItemViewModel> statViewModels = new();

        public StatsListViewModel(CharacterInfo characterInfo)
        {
            this.characterInfo = characterInfo;

            var statChanges = new List<IObservable<Unit>>();

            statChanges.Add(characterInfo.OnStatAddedAsObservable()
                .Select(_ => Unit.Default));
            statChanges.Add(characterInfo.OnStatRemovedAsObservable()
                .Select(_ => Unit.Default));

            foreach (var stat in characterInfo.Stats)
            {
                var statVm = new StatItemViewModel(stat);
                statViewModels[stat] = statVm;
                statChanges.Add(stat.Name.Select(_ => Unit.Default));
                statChanges.Add(stat.Value.Select(_ => Unit.Default));
            }

            Stats = Observable.Merge(statChanges)
                .Select(_ => GetStatViewModels())
                .StartWith(GetStatViewModels());
        }

        private IStatItemViewModel[] GetStatViewModels()
        {
            return characterInfo.GetStats()
                .Select(stat => statViewModels[stat])
                .Cast<IStatItemViewModel>()
                .ToArray();
        }

        public void Dispose()
        {
            foreach (var statVm in statViewModels.Values)
            {
                statVm.Dispose();
            }
            statViewModels.Clear();
            disposables.Dispose();
        }
    }
}