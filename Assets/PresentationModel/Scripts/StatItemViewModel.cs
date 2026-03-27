using UniRx;

namespace Lessons.Architecture.PM
{
    public sealed class StatItemViewModel : IStatItemViewModel
    {
        public IReadOnlyReactiveProperty<string> StatText { get; }

        private readonly CompositeDisposable disposables = new();

        public StatItemViewModel(CharacterStat stat)
        {
            StatText = stat.Name
                .CombineLatest(stat.Value, (name, value) => $"{name}: {value}")
                .ToReadOnlyReactiveProperty();
        }

        public void Dispose()
        {
            disposables.Dispose();
        }
    }
}