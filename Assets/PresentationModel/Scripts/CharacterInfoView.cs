using UnityEngine;
using UnityEngine.UI;
using UniRx;

namespace Lessons.Architecture.PM
{
    public sealed class CharacterInfoView : MonoBehaviour
    {
        [SerializeField] private Text currentLevel;
        [SerializeField] private Text currentExperience;
        [SerializeField] private Image progressBarExperience;
        [SerializeField] private Sprite progressBarCompleted;
        [SerializeField] private Sprite progressBarNotCompleted;
        [SerializeField] private Button levelUpButton;
        [SerializeField] private Sprite inactiveButtonSprite;
        [SerializeField] private Sprite activeButtonSprite;

        private ICharacterInfoViewModel viewModel;

        public void Show(ICharacterInfoViewModel viewModel)
        {
            this.viewModel = viewModel;

            gameObject.SetActive(true);

            viewModel.LevelText
                .Subscribe(text => currentLevel.text = text)
                .AddTo(this);

            viewModel.ExperienceText
                .Subscribe(text => currentExperience.text = text)
                .AddTo(this);

            viewModel.ExperienceFillAmount
                .Subscribe(fillAmount => progressBarExperience.fillAmount = fillAmount)
                .AddTo(this);

            viewModel.CanLevelUp
                .Subscribe(canLevelUp =>
                {
                    if (canLevelUp)
                    {
                        progressBarExperience.sprite = progressBarCompleted;
                        levelUpButton.image.sprite = activeButtonSprite;
                        levelUpButton.interactable = true;
                    }
                    else
                    {
                        progressBarExperience.sprite = progressBarNotCompleted;
                        levelUpButton.image.sprite = inactiveButtonSprite;
                        levelUpButton.interactable = false;
                    }
                })
                .AddTo(this);

            levelUpButton.onClick.AddListener(OnLevelUpClicked);
        }

        private void OnLevelUpClicked()
        {
            viewModel?.LevelUp();
        }

        private void OnDestroy()
        {
            levelUpButton.onClick.RemoveListener(OnLevelUpClicked);
        }
    }
}