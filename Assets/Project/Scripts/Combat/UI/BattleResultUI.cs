using UnityEngine;
using TMPro;

namespace ProjectInsomnia.Combat
{
    public class BattleResultUI : MonoBehaviour
    {
        [Header("UI")]
        [SerializeField]
        private GameObject panel;

        [SerializeField]
        private TMP_Text resultText;

        private void Awake()
        {
            Hide();
        }

        private void EnsurePanelReference()
        {
            if (panel == null)
            {
                panel = gameObject;
            }
        }

        public void ShowVictory()
        {
            EnsurePanelReference();

            gameObject.SetActive(true);

            if (panel != null)
                panel.SetActive(true);

            if (resultText != null)
                resultText.text = "VICTORY";

            Debug.Log("VICTORY UI SHOWN");
        }

        public void ShowDefeat()
        {
            EnsurePanelReference();

            gameObject.SetActive(true);

            if (panel != null)
                panel.SetActive(true);

            if (resultText != null)
                resultText.text = "DEFEAT";

            Debug.Log("DEFEAT UI SHOWN");
        }

        public void Hide()
        {
            if (panel != null)
                panel.SetActive(false);
        }
    }
}