using UnityEngine;
using UniRx;

namespace Lessons.Architecture.PM
{
    public sealed class StatsListView : MonoBehaviour
    {
        [SerializeField] private StatItemView[] statItems;

        private IStatsListViewModel viewModel;

        public void Show(IStatsListViewModel viewModel)
        {
            this.viewModel = viewModel;

            gameObject.SetActive(true);

            viewModel.Stats
                .Subscribe(stats =>
                {
                    for (int i = 0; i < statItems.Length && i < stats.Length; i++)
                    {
                        statItems[i].Show(stats[i]);
                        statItems[i].gameObject.SetActive(true);
                    }
                    for (int i = stats.Length; i < statItems.Length; i++)
                    {
                        statItems[i].gameObject.SetActive(false);
                    }
                })
                .AddTo(this);
        }
    }
}