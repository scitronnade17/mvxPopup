using UnityEngine;
using UnityEngine.UI;
using UniRx;

namespace Lessons.Architecture.PM
{
    public sealed class CharacterPopupView : MonoBehaviour
    {
        [SerializeField] private Text characterName;
        [SerializeField] private Text description;
        [SerializeField] private Image icon;
        [SerializeField] private Button closeButton;

        [SerializeField] private CharacterInfoView characterInfoView;
        [SerializeField] private StatsListView statsListView;

        private ICharacterPopupViewModel viewModel;

        private void Awake()
        {
            closeButton.onClick.AddListener(Close);
        }

        private void OnDestroy()
        {
            closeButton.onClick.RemoveListener(Close);
        }

        public void Show(ICharacterPopupViewModel viewModel)
        {
            this.viewModel = viewModel;

            gameObject.SetActive(true);

            viewModel.Name
                .Subscribe(name => characterName.text = name)
                .AddTo(this);

            viewModel.Description
                .Subscribe(desc => description.text = desc)
                .AddTo(this);

            viewModel.Icon
                .Subscribe(sprite => icon.sprite = sprite)
                .AddTo(this);

            characterInfoView.Show(viewModel.CharacterInfoViewModel);
            statsListView.Show(viewModel.StatsListViewModel);
        }

        public void Close()
        {
            gameObject.SetActive(false);
        }
    }
}