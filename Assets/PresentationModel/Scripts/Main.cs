using UnityEngine;

namespace Lessons.Architecture.PM
{
    public sealed class Main : MonoBehaviour
    {
        [SerializeField] private Character character;
        [SerializeField] private CharacterView characterView;
        public CharacterViewModel CharacterViewModel { get; private set; }

        private void Start()
        {
            CharacterViewModel = new(character);
            characterView.Show(CharacterViewModel);
        }
     
        private void OnDestroy()
        {
            CharacterViewModel?.Dispose();
        }

    }
}