using System.Collections.Generic;
using ProjectInsomnia.Data;
using ProjectInsomnia.Runtime;
using UnityEngine;

namespace ProjectInsomnia.Combat
{
    public class BattleManager : MonoBehaviour
    {
        [Header("Player Party")]
        [SerializeField]
        private CharacterData[] playerCharacters;

        [Header("Enemies")]
        [SerializeField]
        private EnemyData[] enemies;

        [Header("Starting Resources")]
        [SerializeField]
        private int startingShard = 0;

        [SerializeField]
        private int maxShard = 8;

        [Header("Target Selection UI")]
        [SerializeField]
        private TargetSelectionUI targetSelectionUI;

        [Header("Character UI")]
        [SerializeField]
        private CharacterUI[] characterUIs;

        [Header("Enemy UI")]
        [SerializeField]
        private EnemyUIController enemyUIController;

        [Header("Battle Result UI")]
        [SerializeField]
        private BattleResultUI battleResultUI;

        [Header("Hand UI")]
        [SerializeField]
        private HandUIController handUIController;

        [Header("Card Action UI")]
        [SerializeField]
        private CardActionUI cardActionUI;

        [Header("Battle HUD")]
        [SerializeField]
        private BattleHUDController battleHUD;
        private BattleState battleState;

        private TurnManager turnManager;
        private PlayerTurnController playerTurnController;
        private EnemyTurnController enemyTurnController;

        private CardDeckRuntime cardDeck;
        private CardPoolRuntime cardPoolRuntime;

        private CardDrawController cardDrawController;
        private CardDiscardController cardDiscardController;
        private CardPlayController cardPlayController;
        private CardTargetSelector cardTargetSelector;

        private CardRuntime pendingCard;
        private bool isSelectingTarget;

        private void Start()
        {
            InitializeBattle();
        }

        private void InitializeBattle()
        {
            List<CharacterRuntime> runtimeCharacters = new List<CharacterRuntime>();

            foreach (CharacterData data in playerCharacters)
            {
                if (data == null)
                    continue;

                runtimeCharacters.Add(new CharacterRuntime(data));
            }

            List<EnemyRuntime> runtimeEnemies = new List<EnemyRuntime>();

            foreach (EnemyData data in enemies)
            {
                if (data == null)
                    continue;

                runtimeEnemies.Add(new EnemyRuntime(data));
            }

            battleState = new BattleState(
                runtimeCharacters,
                runtimeEnemies,
                startingShard,
                maxShard
            );

            InitializeControllers();

            InitializeUI(runtimeEnemies);

            BuildCardPool(runtimeCharacters);

            RefreshCharacterUI();
            RefreshEnemyUI();
            RefreshHandUI();

            Debug.Log("=================================");
            Debug.Log("BATTLE INITIALIZED");
            Debug.Log($"Player Characters: {runtimeCharacters.Count}");
            Debug.Log($"Enemies: {runtimeEnemies.Count}");
            Debug.Log("=================================");

            StartPlayerTurn();
        }

        private void InitializeControllers()
        {
            cardDeck = new CardDeckRuntime();

            cardPoolRuntime = new CardPoolRuntime();

            turnManager = new TurnManager(battleState);

            playerTurnController = new PlayerTurnController(battleState);

            enemyTurnController = new EnemyTurnController(battleState);

            cardDrawController = new CardDrawController(cardPoolRuntime, cardDeck);

            cardDiscardController = new CardDiscardController(cardDeck, battleState);

            cardPlayController = new CardPlayController(battleState, cardDeck);

            cardTargetSelector = new CardTargetSelector(battleState);
        }

        private void InitializeUI(List<EnemyRuntime> runtimeEnemies)
        {
            if (enemyUIController != null)
            {
                enemyUIController.Initialize(runtimeEnemies);
            }

            if (targetSelectionUI != null)
            {
                targetSelectionUI.Initialize();
            }
        }

        // =========================================================
        // TURN FLOW
        // =========================================================

        public void EndPlayerTurn()
        {
            if (battleState == null)
                return;

            if (battleState.IsBattleOver)
                return;

            turnManager.EndPlayerTurn();

            if (battleState.Phase != BattlePhase.EnemyTurn)
                return;

            RefreshBattleHUD();

            enemyTurnController.ExecuteEnemyTurn();

            CheckBattleResult();

            RefreshCharacterUI();
            RefreshEnemyUI();

            if (!battleState.IsBattleOver)
            {
                StartPlayerTurn();
            }
        }

        private void StartPlayerTurn()
        {
            if (battleState == null)
                return;

            if (battleState.IsBattleOver)
                return;

            turnManager.StartPlayerTurn();

            DrawCardsForPlayerTurn();

            RefreshCharacterUI();
            RefreshHandUI();
            RefreshBattleHUD();
        }

        // =========================================================
        // BASIC ATTACK
        // =========================================================

        public void BasicAttack(int characterIndex, int enemyIndex)
        {
            if (battleState == null)
                return;

            if (battleState.IsBattleOver)
                return;

            if (characterIndex < 0 || characterIndex >= battleState.PlayerCharacters.Count)
            {
                Debug.LogWarning($"Invalid character index: {characterIndex}");

                return;
            }

            if (enemyIndex < 0 || enemyIndex >= battleState.Enemies.Count)
            {
                Debug.LogWarning($"Invalid enemy index: {enemyIndex}");

                return;
            }

            bool success = playerTurnController.TryBasicAttack(
                battleState.PlayerCharacters[characterIndex],
                battleState.Enemies[enemyIndex]
            );

            if (!success)
                return;

            CheckBattleResult();

            RefreshCharacterUI();
            RefreshEnemyUI();
            RefreshBattleHUD();
        }

        // =========================================================
        // CARD DRAW
        // =========================================================

        private void DrawCardsForPlayerTurn()
        {
            // TEMPORARY:
            // Mind System belum diimplementasikan.
            int mindLevel = 4;

            int drawCount = CardDrawRules.CalculateDrawCount(mindLevel);

            Debug.Log(
                $"CARD DRAW | "
                    + $"Hand: {cardDeck.Hand.Count}/"
                    + $"{CardDeckRuntime.MAX_HAND_CAPACITY} | "
                    + $"Draw: {drawCount}"
            );

            List<CardRuntime> drawnCards = cardDrawController.Draw(drawCount);

            Debug.Log($"Cards Drawn: {drawnCards.Count}");

            Debug.Log(
                $"Hand After Draw: "
                    + $"{cardDeck.Hand.Count}/"
                    + $"{CardDeckRuntime.MAX_HAND_CAPACITY}"
            );

            Debug.Log($"Discard Pile: " + $"{cardDeck.DiscardPile.Count}");
        }

        // =========================================================
        // CARD PLAY
        // =========================================================

        public void PlayCardFromUI(CardRuntime card)
        {
            if (card == null)
            {
                Debug.LogWarning("PlayCardFromUI: Card is null.");

                return;
            }

            if (battleState == null)
                return;

            if (battleState.IsBattleOver)
                return;

            if (battleState.Phase != BattlePhase.PlayerTurn)
            {
                Debug.LogWarning("Cannot play card outside Player Turn.");

                return;
            }

            if (cardDeck == null || !cardDeck.Hand.Contains(card))
            {
                Debug.LogWarning($"Card is not in hand → " + $"{card.Data.CardName}");

                return;
            }

            if (isSelectingTarget)
            {
                Debug.LogWarning("Already selecting a target.");

                return;
            }

            int cost = card.Data.Cost;

            if (battleState != null && battleState.CurrentShard < cost)
            {
                Debug.Log(
                    $"Cannot play {card.Data.CardName}. "
                        + $"Cost: {cost} | Current Shard: {battleState.CurrentShard}"
                );

                return;
            }

            pendingCard = card;

            StartTargetSelectionFromUI();
        }

        public void SelectCardFromUI(CardRuntime card)
        {
            if (battleState == null)
                return;

            if (battleState.IsBattleOver)
                return;

            if (battleState.Phase != BattlePhase.PlayerTurn)
                return;

            if (card == null)
                return;

            if (cardDeck == null ||
                !cardDeck.Hand.Contains(card))
            {
                Debug.LogWarning(
                    $"Cannot select card → " +
                    $"{card.Data.CardName}"
                );

                return;
            }

            pendingCard = card;

            Debug.Log(
                $"CARD SELECTED → " +
                $"{card.Data.CardName}"
            );

            if (cardActionUI != null)
                cardActionUI.Show();
        }

        public void PlaySelectedCard()
        {
            if (pendingCard == null)
            {
                Debug.LogWarning(
                    "Cannot play → No card selected."
                );

                return;
            }

            CardRuntime card = pendingCard;

            PlayCardFromUI(card);
        }

        public void DiscardSelectedCard()
        {
            if (pendingCard == null)
            {
                Debug.LogWarning(
                    "Cannot discard → No card selected."
                );

                return;
            }

            CardRuntime card = pendingCard;

            bool success =
                cardDiscardController.ManualDiscard(card);

            if (!success)
                return;

            Debug.Log(
                $"CARD DISCARDED → " +
                $"{card.Data.CardName}"
            );

            pendingCard = null;

            RefreshHandUI();
            RefreshBattleHUD();
        }

        public void CancelCardSelection()
        {
            if (pendingCard == null)
                return;

            Debug.Log(
                $"CARD SELECTION CANCELLED → " +
                $"{pendingCard.Data.CardName}"
            );

            pendingCard = null;
        }

        private void StartTargetSelectionFromUI()
        {
            if (pendingCard == null)
                return;

            if (cardTargetSelector == null)
            {
                Debug.LogError("CardTargetSelector is null.");

                return;
            }

            if (targetSelectionUI == null)
            {
                Debug.LogError("TargetSelectionUI is null.");

                return;
            }

            isSelectingTarget = true;

            cardTargetSelector.StartTargetSelection(pendingCard);

            if (handUIController != null)
            {
                handUIController.SetInteractionEnabled(false);
            }

            targetSelectionUI.Show(
                pendingCard,
                battleState.Enemies.ToArray(),
                OnTargetSelectedFromUI
            );
        }

        private void OnTargetSelectedFromUI(EnemyRuntime target)
        {
            if (pendingCard == null)
                return;

            if (target == null)
                return;

            EnemyRuntime validatedTarget = cardTargetSelector.SelectTarget(target);

            if (validatedTarget == null)
                return;

            bool success = cardPlayController.TryPlayCard(pendingCard, validatedTarget);

            if (!success)
            {
                Debug.LogWarning($"CARD PLAY FAILED → {pendingCard.Data.CardName}");

                // rollback UI / selection state so buttons are usable again
                pendingCard = null;
                isSelectingTarget = false;

                if (handUIController != null)
                {
                    handUIController.SetInteractionEnabled(true);
                }

                if (targetSelectionUI != null)
                {
                    targetSelectionUI.Hide();
                }

                return;
            }

            Debug.Log($"CARD PLAY SUCCESS → " + $"{pendingCard.Data.CardName}");

            pendingCard = null;
            isSelectingTarget = false;

            if (handUIController != null)
            {
                handUIController.SetInteractionEnabled(true);
            }

            if (targetSelectionUI != null)
            {
                targetSelectionUI.Hide();
            }

            RefreshHandUI();
            RefreshEnemyUI();
            RefreshBattleHUD();

            CheckBattleResult();
        }

        // =========================================================
        // TARGET SELECTION
        // =========================================================

        public void SelectTargetFromUI(int index)
        {
            if (!isSelectingTarget)
            {
                Debug.LogWarning("Target selection is not active.");

                return;
            }

            if (battleState == null || battleState.Enemies == null)
            {
                return;
            }

            if (index < 0 || index >= battleState.Enemies.Count)
            {
                Debug.LogWarning($"Invalid target index: {index}");

                return;
            }

            OnTargetSelectedFromUI(battleState.Enemies[index]);
        }

        public void CancelTargetSelectionFromUI()
        {
            if (!isSelectingTarget)
                return;

            cardTargetSelector.CancelTargetSelection();

            pendingCard = null;
            isSelectingTarget = false;

            if (handUIController != null)
            {
                handUIController.SetInteractionEnabled(true);
            }

            if (targetSelectionUI != null)
            {
                targetSelectionUI.Hide();
            }

            Debug.Log("TARGET SELECTION CANCELLED → UI");
        }

        // =========================================================
        // CARD POOL
        // =========================================================

        private void BuildCardPool(List<CharacterRuntime> characters)
        {
            foreach (CharacterRuntime character in characters)
            {
                if (character == null)
                    continue;

                if (character.Data.StartingCards == null)
                    continue;

                foreach (CardData cardData in character.Data.StartingCards)
                {
                    if (cardData == null)
                        continue;

                    cardPoolRuntime.AddCard(cardData);
                }
            }

            Debug.Log($"Card Pool: " + $"{cardPoolRuntime.Count} unique cards.");
        }

        // =========================================================
        // UI
        // =========================================================

        private void RefreshHandUI()
        {
            if (handUIController == null)
                return;

            handUIController.RefreshHand(cardDeck.Hand);
        }

        private void RefreshCharacterUI()
        {
            if (battleState == null)
                return;

            if (characterUIs == null)
                return;

            for (int i = 0; i < characterUIs.Length; i++)
            {
                if (characterUIs[i] == null)
                    continue;

                if (i >= battleState.PlayerCharacters.Count)
                {
                    characterUIs[i].gameObject.SetActive(false);

                    continue;
                }

                CharacterRuntime character = battleState.PlayerCharacters[i];

                if (character == null)
                {
                    characterUIs[i].gameObject.SetActive(false);

                    continue;
                }

                characterUIs[i].gameObject.SetActive(true);

                characterUIs[i].Setup(character);
            }
        }

        private void RefreshEnemyUI()
        {
            if (enemyUIController == null)
                return;

            enemyUIController.Refresh();
        }

        private void RefreshBattleHUD()
        {
            if (battleHUD == null)
                return;
            battleHUD.Refresh(battleState);
        }

        // =========================================================
        // BATTLE RESULT
        // =========================================================

        private void CheckBattleResult()
        {
            if (battleState == null)
                return;

            if (battleState.IsBattleOver)
                return;

            if (battleState.AreAllEnemiesDead())
            {
                battleState.SetVictory();
                ShowVictoryUI();
                return;
            }

            bool allCharactersDead = true;

            foreach (CharacterRuntime character in battleState.PlayerCharacters)
            {
                if (character == null)
                    continue;

                if (!character.IsDead)
                {
                    allCharactersDead = false;
                    break;
                }
            }

            if (allCharactersDead)
            {
                battleState.SetDefeat();
                ShowDefeatUI();
            }
        }

        private void ShowVictoryUI()
        {
            if (battleResultUI != null)
            {
                battleResultUI.ShowVictory();
            }
        }

        private void ShowDefeatUI()
        {
            if (battleResultUI != null)
            {
                battleResultUI.ShowDefeat();
            }
        }
    }
}
