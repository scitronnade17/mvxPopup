using UnityEngine;
using UnityEngine.UI;
using UniRx;

namespace Lessons.Architecture.PM
{
    public sealed class StatItemView : MonoBehaviour
    {
        [SerializeField] private Text statText;

        private IStatItemViewModel viewModel;

        public void Show(IStatItemViewModel viewModel)
        {
            this.viewModel = viewModel;

            viewModel.StatText
                .Subscribe(text => statText.text = text)
                .AddTo(this);
        }
    }
}