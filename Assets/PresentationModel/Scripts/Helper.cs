using UnityEngine;

namespace Lessons.Architecture.PM
{

    public sealed class Helper : MonoBehaviour
    {
        [SerializeField] private int currency;
        [SerializeField] private Main main;
        [SerializeField] private CharacterView characterView;
        public void AddXP()
        {
            main.CharacterViewModel.PlayerLevel.AddExperience(currency);
        }

        public void ShowPopup()
        {
            characterView.Show(main.CharacterViewModel);
        }

    }
}