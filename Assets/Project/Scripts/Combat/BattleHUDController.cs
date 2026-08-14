using TMPro;
using UnityEngine;
using ProjectInsomnia.Runtime;

namespace ProjectInsomnia.Combat
{
    public class BattleHUDController : MonoBehaviour
    {
        [Header("Shard")]
        [SerializeField]
        private TMP_Text shardText;

        [Header("Action Count")]
        [SerializeField]
        private TMP_Text actionCountText;

        [Header("Turn Indicator")]
        [SerializeField]
        private TMP_Text turnIndicatorText;

        public void Refresh(BattleState battleState)
        {
            if (battleState == null)
                return;

            RefreshShard(battleState);
            RefreshActionCount(battleState);
            RefreshTurnIndicator(battleState);
        }

        private void RefreshShard(BattleState battleState)
        {
            if (shardText == null)
                return;

            shardText.text =
                $"Shard: {battleState.CurrentShard}/{battleState.MaxShard}";
        }

        private void RefreshActionCount(BattleState battleState)
        {
            if (actionCountText == null)
                return;

            int currentActions = 0;

            foreach (CharacterRuntime character in battleState.PlayerCharacters)
            {
                if (character == null)
                    continue;

                if (character.IsDead)
                    continue;

                currentActions += character.CurrentActionCount;
            }

            actionCountText.text =
                $"Actions: {currentActions}";
        }

        private void RefreshTurnIndicator(BattleState battleState)
        {
            if (turnIndicatorText == null)
                return;

            switch (battleState.Phase)
            {
                case BattlePhase.PlayerTurn:
                    turnIndicatorText.text = "PLAYER TURN";
                    break;

                case BattlePhase.EnemyTurn:
                    turnIndicatorText.text = "ENEMY TURN";
                    break;

                case BattlePhase.Victory:
                    turnIndicatorText.text = "VICTORY";
                    break;

                case BattlePhase.Defeat:
                    turnIndicatorText.text = "DEFEAT";
                    break;

                default:
                    turnIndicatorText.text = "";
                    break;
            }
        }
    }
}
