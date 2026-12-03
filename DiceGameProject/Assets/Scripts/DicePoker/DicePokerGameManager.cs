using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DiceGames.Core;
using DiceGames.AI;

namespace DiceGames.DicePoker
{
    public enum PokerPhase { PlayerRoll, PlayerReroll, AITurn, ShowResult, GameOver }

    /// <summary>
    /// Witcher-style Dice Poker: both sides roll 5 dice, up to 2 rerolls each.
    /// Best poker hand wins the round. First to 3 round wins takes the match.
    /// </summary>
    public class DicePokerGameManager : MonoBehaviour
    {
        public static DicePokerGameManager Instance { get; private set; }

        [Header("References")]
        [SerializeField] private DiceRoller playerRoller;
        [SerializeField] private DiceRoller aiRoller;
        [SerializeField] private DicePokerAI ai;
        [SerializeField] private DicePokerUIManager ui;

        public int PlayerWins  { get; private set; }
        public int AIWins      { get; private set; }
        public int RerollsLeft { get; private set; }
        public PokerPhase Phase { get; private set; }

        private const int RerollsPerTurn = 2;
        private const int WinsNeeded = 3;

        private void Awake()
        {
            if (Instance != null) { Destroy(gameObject); return; }
            Instance = this;
        }

        private void Start()
        {
            playerRoller.InitDice(5, pokerStyle: true);
            aiRoller.InitDice(5, pokerStyle: true);
            StartNewRound();
        }

        private void StartNewRound()
        {
            RerollsLeft = RerollsPerTurn;
            Phase = PokerPhase.PlayerRoll;
            playerRoller.ReleaseAllHeld();
            aiRoller.ReleaseAllHeld();
            ui.UpdateUI();
            ui.ShowMessage("Roll your dice!");
        }

        public void PlayerRoll()
        {
            if (Phase != PokerPhase.PlayerRoll && Phase != PokerPhase.PlayerReroll) return;
            StartCoroutine(DoPlayerRoll());
        }

        public void PlayerStand()
        {
            if (Phase != PokerPhase.PlayerReroll) return;
            StartCoroutine(DoAITurn());
        }

        public void ToggleDieHeld(int index)
        {
            if (Phase != PokerPhase.PlayerReroll) return;
            Die die = playerRoller.Dice[index];
            die.SetHeld(!die.IsHeld);
        }

        private IEnumerator DoPlayerRoll()
        {
            ui.SetInputEnabled(false);
            yield return StartCoroutine(playerRoller.AnimateRoll());
            playerRoller.RollUnheld();

            if (Phase == PokerPhase.PlayerRoll)
            {
                Phase = PokerPhase.PlayerReroll;
                ui.ShowMessage($"Hold dice to keep. Rerolls left: {RerollsLeft}");
            }
            else
            {
                RerollsLeft--;
                if (RerollsLeft <= 0)
                {
                    ui.ShowMessage("No rerolls left — submitting hand...");
                    yield return new WaitForSeconds(0.8f);
                    StartCoroutine(DoAITurn());
                    yield break;
                }
                ui.ShowMessage($"Rerolls left: {RerollsLeft}. Hold dice or Stand.");
            }

            ui.SetInputEnabled(true);
            ui.UpdateUI();
        }

        private IEnumerator DoAITurn()
        {
            Phase = PokerPhase.AITurn;
            ui.ShowMessage("AI is rolling...");
            ui.SetInputEnabled(false);

            yield return StartCoroutine(aiRoller.AnimateRoll());
            aiRoller.RollUnheld();
            yield return new WaitForSeconds(0.8f);

            for (int r = 0; r < RerollsPerTurn; r++)
            {
                var aiVals = aiRoller.GetAllValues();
                if (ai.ShouldStand(aiVals)) break;

                var keepIdx = ai.DecideWhichToKeep(aiVals);
                for (int i = 0; i < aiRoller.Dice.Count; i++)
                    aiRoller.Dice[i].SetHeld(keepIdx.Contains(i));

                yield return StartCoroutine(aiRoller.AnimateRoll());
                aiRoller.RollUnheld();
                yield return new WaitForSeconds(0.6f);
            }

            yield return StartCoroutine(ShowResult());
        }

        private IEnumerator ShowResult()
        {
            Phase = PokerPhase.ShowResult;
            var playerHand = DicePokerScorer.Evaluate(playerRoller.GetAllValues());
            var aiHand     = DicePokerScorer.Evaluate(aiRoller.GetAllValues());
            int cmp = DicePokerScorer.Compare(playerHand, aiHand);

            string msg;
            if      (cmp > 0) { PlayerWins++; msg = $"You win! {playerHand.HandName} beats {aiHand.HandName}"; }
            else if (cmp < 0) { AIWins++;     msg = $"AI wins. {aiHand.HandName} beats {playerHand.HandName}"; }
            else              {               msg = $"Draw — both have {playerHand.HandName}"; }

            ui.ShowResult(playerHand.HandName, aiHand.HandName, msg);
            yield return new WaitForSeconds(2.5f);

            if (PlayerWins >= WinsNeeded || AIWins >= WinsNeeded)
            {
                Phase = PokerPhase.GameOver;
                ui.ShowGameOver(PlayerWins >= WinsNeeded);
            }
            else StartNewRound();
        }
    }
}
