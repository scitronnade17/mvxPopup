using UnityEngine;

namespace Lessons.Architecture.PM
{
    public sealed class Main : MonoBehaviour
    {
        [SerializeField] private Character character;
        [SerializeField] private CharacterPopupView characterPopupView;

        public CharacterPopupViewModel CharacterPopupViewModel { get; private set; }
        public PlayerLevel PlayerLevel { get; private set; }

        private void Start()
        {
            PlayerLevel = new PlayerLevel();
            CharacterPopupViewModel = new CharacterPopupViewModel(character, PlayerLevel);
            characterPopupView.Show(CharacterPopupViewModel);
        }

        private void OnDestroy()
        {
            CharacterPopupViewModel?.Dispose();
        }
    }
}