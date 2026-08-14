using UnityEngine;
using TMPro;
using ProjectInsomnia.Runtime;

namespace ProjectInsomnia.Combat
{
    public class CharacterUI : MonoBehaviour
    {
        [Header("UI")]
        [SerializeField]
        private TMP_Text characterNameText;

        [SerializeField]
        private TMP_Text hpText;

        private CharacterRuntime character;

        public void Setup(CharacterRuntime runtime)
        {
            character = runtime;

            if (character == null)
            {
                Debug.LogWarning("CharacterUI: CharacterRuntime is null.");
                return;
            }

            Refresh();
        }

        public void Refresh()
        {
            if (character == null)
                return;

            if (characterNameText != null)
            {
                characterNameText.text =
                    character.Data.CharacterName;
            }

            if (hpText != null)
            {
                hpText.text =
                    $"HP {character.CurrentHP}/{character.MaxHP}";
            }
        }
    }
}