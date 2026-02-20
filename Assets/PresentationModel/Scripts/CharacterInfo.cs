using System;
using System.Collections.Generic;
using System.Linq;
using UniRx;

namespace Lessons.Architecture.PM
{
    public sealed class CharacterInfo
    {
        public IReadOnlyReactiveCollection<CharacterStat> Stats => stats;
        private readonly ReactiveCollection<CharacterStat> stats = new();
        public IObservable<CharacterStat> OnStatAddedAsObservable() => stats.ObserveAdd().Select(x => x.Value);
        public IObservable<CharacterStat> OnStatRemovedAsObservable() => stats.ObserveRemove().Select(x => x.Value);
        
        public void AddStat(CharacterStat stat) => stats.Add(stat);
        public void RemoveStat(CharacterStat stat) => stats.Remove(stat);

        public CharacterStat GetStat(string name)
        {
            foreach (var stat in this.stats)
            {
                if (stat.Name.Value == name)
                {
                    return stat;
                }
            }

            throw new Exception($"Stat {name} is not found!");
        }

        public CharacterStat[] GetStats()
        {
            return this.stats.ToArray();
        }
    }
}