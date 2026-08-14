using UnityEngine;
using TMPro;
using ProjectInsomnia.Runtime;

namespace ProjectInsomnia.UI
{
    public class EnemyUI : MonoBehaviour
    {
        [Header("UI")]
        [SerializeField]
        private TMP_Text enemyNameText;

        [SerializeField]
        private TMP_Text hpText;

        private EnemyRuntime enemy;

        public void SetEnemy(EnemyRuntime runtime)
        {
            enemy = runtime;

            Refresh();
        }

        public void Refresh()
        {
            if (enemy == null)
                return;

            if (enemy.IsDead)
            {
                HandleDeath();
                return;
            }

            if (enemyNameText != null)
            {
                enemyNameText.text =
                    enemy.Data.EnemyName;
            }

            if (hpText != null)
            {
                hpText.text =
                    $"HP: {enemy.CurrentHP}/{enemy.MaxHP}";
            }
        }

        private void HandleDeath()
        {
            Debug.Log(
                $"ENEMY UI DEATH → {enemy.Data.EnemyName}"
            );

            if (enemyNameText != null)
            {
                enemyNameText.text = "DEAD";
            }

            if (hpText != null)
            {
                hpText.text = "HP: 0/0";
            }
        }
    }
}