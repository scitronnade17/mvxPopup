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

        private void Awake()
        {
            closeButton.onClick.AddListener(Close);
            levelUpButton.onClick.AddListener(LevelUp);
        }
        private void OnDestroy()
        {
            closeButton.onClick.RemoveListener(Close);
            levelUpButton.onClick.RemoveListener(LevelUp);

            if (viewModel != null)
            {
                viewModel.OnCharacterChanged -= UpdateCharacterView;
            }
        }

        public void Show(ICharacterViewModel _viewModel)
        {
            if (viewModel != null)
            {
                viewModel.OnCharacterChanged -= UpdateCharacterView;
            }

            viewModel = _viewModel;
            viewModel.OnCharacterChanged += UpdateCharacterView;
            
            gameObject.SetActive(true);
            UpdateCharacterView(viewModel);
        }

        private void UpdateCharacterView(ICharacterViewModel _viewModel)
        {
            characterName.text = _viewModel.Name;
            description.text = _viewModel.Description;
            icon.sprite = _viewModel.Icon;
            currentLevel.text = $"Level: {_viewModel.CurrentLevel}";
            currentExperience.text = $"XP: {_viewModel.CurrentExperience}/{_viewModel.RequiredExperience}";

            progressBarExperience.fillAmount = (float)_viewModel.CurrentExperience / _viewModel.RequiredExperience;
            if ((float)_viewModel.CurrentExperience != _viewModel.RequiredExperience)
            {
                progressBarExperience.sprite = progressBarNotCompleted;
                levelUpButton.image.sprite = InactiveButton;
            }
            else
            {
                progressBarExperience.sprite = progressBarCompleted;
                levelUpButton.image.sprite = ActiveButton;
            }

            if (_viewModel is CharacterViewModel model)
            {
                var characterStats = model.Stats;
                for (int i = 0; i < stats.Length && i < characterStats.Length; i++)
                {
                    stats[i].text = $"{characterStats[i].Name}: {characterStats[i].Value}";
                } 
            }        
        }

        public void Close()
        {
            gameObject.SetActive(false);
        }
         
        private void LevelUp()
        {
            viewModel?.LevelUp();
        }
    }
}