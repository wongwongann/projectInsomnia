using UnityEngine;
using ProjectInsomnia.Runtime;

namespace ProjectInsomnia.Combat
{
    public class EnemyUIController : MonoBehaviour
    {
        [Header("Enemy UI")]
        [SerializeField]
        private ProjectInsomnia.UI.EnemyUI[] enemyUIs;

        public void Initialize(
            System.Collections.Generic.List<EnemyRuntime> enemies)
        {
            if (enemies == null)
            {
                Debug.LogWarning(
                    "EnemyUIController: Enemy list is null."
                );

                return;
            }

            for (int i = 0; i < enemyUIs.Length; i++)
            {
                if (enemyUIs[i] == null)
                    continue;

                if (i >= enemies.Count ||
                    enemies[i] == null)
                {
                    enemyUIs[i].gameObject.SetActive(false);
                    continue;
                }

                enemyUIs[i].gameObject.SetActive(true);

                enemyUIs[i].SetEnemy(
                    enemies[i]
                );
            }

            Debug.Log(
                $"ENEMY UI INITIALIZED → {enemies.Count} enemies"
            );
        }

        public void Refresh()
        {
            if (enemyUIs == null)
                return;

            foreach (
                ProjectInsomnia.UI.EnemyUI enemyUI
                in enemyUIs
            )
            {
                if (enemyUI == null)
                    continue;

                enemyUI.Refresh();
            }

            Debug.Log("ENEMY UI REFRESH");
        }
    }
}