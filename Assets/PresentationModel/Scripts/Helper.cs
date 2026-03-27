using UnityEngine;

namespace Lessons.Architecture.PM
{
    public sealed class Helper : MonoBehaviour
    {
        [SerializeField] private int currency;
        [SerializeField] private Main main;
        [SerializeField] private CharacterPopupView characterPopupView;

        public void AddXP()
        {
            main.PlayerLevel?.AddExperience(currency);
        }

        public void ShowPopup()
        {
            characterPopupView.Show(main.CharacterPopupViewModel);
        }
    }
}