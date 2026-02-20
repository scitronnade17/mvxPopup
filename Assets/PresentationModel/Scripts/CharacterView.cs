using System;
using UniRx;
using UnityEngine;
using UnityEngine.UI;

namespace Lessons.Architecture.PM
{
    public sealed class CharacterView : MonoBehaviour
    {
        [SerializeField] private Text characterName;
        [SerializeField] private Text description;
        [SerializeField] private Image icon;

        [SerializeField] private Text currentLevel;
        [SerializeField] private Text currentExperience;
        [SerializeField] private Image progressBarExperience;
        [SerializeField] private Sprite progressBarCompleted;
        [SerializeField] private Sprite progressBarNotCompleted;

        [SerializeField] private Text[] stats;

        [SerializeField] Button levelUpButton;
        [SerializeField] private Button closeButton;
        [SerializeField] private Sprite InactiveButton;
        [SerializeField] private Sprite ActiveButton;

        private ICharacterViewModel viewModel;

        private readonly CompositeDisposable disposables = new();

        private void Awake()
        {
            closeButton.onClick.AddListener(Close);
            levelUpButton.onClick.AddListener(LevelUp);
        }
        private void OnDestroy()
        {
            closeButton.onClick.RemoveListener(Close);
            levelUpButton.onClick.RemoveListener(LevelUp);

            disposables.Dispose();
        }

        public void Show(ICharacterViewModel _viewModel)
        {
            disposables.Clear();
            if (viewModel != null)
            {
                viewModel.Dispose();
            }

            viewModel = _viewModel;
            
            gameObject.SetActive(true);
            UpdateCharacterView(viewModel);
        }

        private void UpdateCharacterView(ICharacterViewModel _viewModel)
        {
            viewModel.Name
                .Subscribe(name => characterName.text = name)
                .AddTo(disposables);

            viewModel.Description
                .Subscribe(desc => description.text = desc)
                .AddTo(disposables);

            viewModel.Icon
                .Subscribe(sprite => icon.sprite = sprite)
                .AddTo(disposables);

            viewModel.CurrentLevel
               .CombineLatest(viewModel.CurrentExperience, viewModel.RequiredExperience,
                   (level, exp, required) => new { level, exp, required })
               .Subscribe(data => {
                   currentLevel.text = $"Level: {data.level}";
                   currentExperience.text = $"XP: {data.exp}/{data.required}";

                   float fillAmount = (float)data.exp / data.required;
                   progressBarExperience.fillAmount = fillAmount;

                   if (data.exp != data.required)
                   {
                       progressBarExperience.sprite = progressBarNotCompleted;
                       levelUpButton.image.sprite = InactiveButton;
                       levelUpButton.interactable = false;
                   }
                   else
                   {
                       progressBarExperience.sprite = progressBarCompleted;
                       levelUpButton.image.sprite = ActiveButton;
                       levelUpButton.interactable = true;
                   }
               })
               .AddTo(disposables);


            viewModel.Stats
                .Subscribe(characterStats => {
                    for (int i = 0; i < stats.Length && i < characterStats.Length; i++)
                    {
                        stats[i].text = $"{characterStats[i].Name.Value}: {characterStats[i].Value.Value}";
                    }
                })
                .AddTo(disposables);
        }

        public void Close()
        {
            disposables.Clear();
            gameObject.SetActive(false);
        }
         
        private void LevelUp()
        {
            viewModel?.LevelUp();
        }
    }
}