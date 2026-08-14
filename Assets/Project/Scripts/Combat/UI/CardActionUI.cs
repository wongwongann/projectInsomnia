using UnityEngine;

namespace ProjectInsomnia.Combat
{
    public class CardActionUI : MonoBehaviour
    {
        [Header("Panel")]
        [SerializeField]
        private GameObject panel;

        [Header("Combat")]
        [SerializeField]
        private BattleManager battleManager;

        private void Awake()
        {
            Hide();
        }

        public void Show()
        {
            if (panel != null)
                panel.SetActive(true);
        }

        public void Hide()
        {
            if (panel != null)
                panel.SetActive(false);
        }

        public void PlaySelectedCard()
        {
            if (battleManager == null)
                return;

            battleManager.PlaySelectedCard();

            Hide();
        }

        public void DiscardSelectedCard()
        {
            if (battleManager == null)
                return;

            battleManager.DiscardSelectedCard();

            Hide();
        }

        public void Cancel()
        {
            if (battleManager == null)
                return;

            battleManager.CancelCardSelection();

            Hide();
        }
    }
}
