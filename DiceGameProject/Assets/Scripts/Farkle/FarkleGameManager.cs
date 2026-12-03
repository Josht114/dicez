using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DiceGames.Core;
using DiceGames.AI;

namespace DiceGames.Farkle
{
    public enum FarklePhase { Rolling, Selecting, GameOver }

    /// <summary>
    /// Core game loop for Farkle. Manages turn flow, scoring and win condition.
    /// </summary>
    public class FarkleGameManager : MonoBehaviour
    {
        public static FarkleGameManager Instance { get; private set; }

        [Header("Settings")]
        [SerializeField] private int winScore = 10000;

        [Header("References")]
        [SerializeField] private DiceRoller diceRoller;
        [SerializeField] private FarkleAI ai;
        [SerializeField] private FarkleUIManager ui;

        public int PlayerTotal { get; private set; }
        public int AITotal    { get; private set; }
        public int TurnScore  { get; private set; }
        public bool IsPlayerTurn { get; private set; } = true;
        public FarklePhase Phase { get; private set; } = FarklePhase.Rolling;

        private void Awake()
        {
            if (Instance != null) { Destroy(gameObject); return; }
            Instance = this;
        }

        private void Start()
        {
            diceRoller.InitDice(6);
            ui.UpdateUI();
        }

        // ── Player Actions ──────────────────────────────────────────────

        public void PlayerRoll()
        {
            if (!IsPlayerTurn || Phase == FarklePhase.GameOver) return;

            if (Phase == FarklePhase.Selecting)
            {
                var held = GetHeldValues();
                if (held.Count == 0) { ui.ShowMessage("Select scoring dice first!"); return; }
                var result = FarkleScorer.Calculate(held);
                if (result.Score == 0) { ui.ShowMessage("Those dice score nothing!"); return; }
                TurnScore += result.Score;
                MarkHeldAsScored();
            }

            StartCoroutine(DoPlayerRoll());
        }

        public void PlayerBank()
        {
            if (!IsPlayerTurn || Phase == FarklePhase.GameOver) return;

            if (Phase == FarklePhase.Selecting)
            {
                var held = GetHeldValues();
                if (held.Count > 0)
                {
                    var r = FarkleScorer.Calculate(held);
                    TurnScore += r.Score;
                }
            }

            if (TurnScore == 0) { ui.ShowMessage("Nothing to bank!"); return; }

            PlayerTotal += TurnScore;
            ui.ShowMessage($"Banked {TurnScore}! Total: {PlayerTotal}");
            TurnScore = 0;

            if (PlayerTotal >= winScore) { EndGame(true); return; }
            StartCoroutine(SwitchToAITurn());
        }

        public void ToggleDieHeld(int index)
        {
            if (!IsPlayerTurn || Phase != FarklePhase.Selecting) return;
            Die die = diceRoller.Dice[index];
            die.SetHeld(!die.IsHeld);
            ui.UpdateUI();
        }

        // ── Roll Logic ────────────────────────────────────────────────

        private IEnumerator DoPlayerRoll()
        {
            Phase = FarklePhase.Rolling;
            ui.SetInputEnabled(false);
            yield return StartCoroutine(diceRoller.AnimateRoll());
            diceRoller.RollUnheld();

            var unheld = GetUnheldValues();
            if (!FarkleScorer.CanScore(unheld))
            {
                ui.ShowMessage($"FARKLE! Lost {TurnScore} turn points.");
                TurnScore = 0;
                yield return new WaitForSeconds(1.5f);
                StartCoroutine(SwitchToAITurn());
                yield break;
            }

            if (diceRoller.Dice.TrueForAll(d => d.IsHeld))
            {
                ui.ShowMessage("HOT DICE! Roll all six again!");
                diceRoller.InitDice(6);
            }

            Phase = FarklePhase.Selecting;
            ui.SetInputEnabled(true);
            ui.UpdateUI();
            ui.ShowMessage($"Select dice to keep. Turn total: {TurnScore}");
        }

        // ── AI Turn ───────────────────────────────────────────────────

        private IEnumerator SwitchToAITurn()
        {
            IsPlayerTurn = false;
            TurnScore = 0;
            diceRoller.InitDice(6);
            ui.UpdateUI();
            ui.ShowMessage("AI's turn...");
            yield return new WaitForSeconds(1f);
            StartCoroutine(AITurnLoop());
        }

        private IEnumerator AITurnLoop()
        {
            while (true)
            {
                Phase = FarklePhase.Rolling;
                yield return StartCoroutine(diceRoller.AnimateRoll());
                diceRoller.RollUnheld();

                var unheld = GetUnheldValues();
                if (!FarkleScorer.CanScore(unheld))
                {
                    ui.ShowMessage($"AI farkled! Lost {TurnScore}.");
                    TurnScore = 0;
                    yield return new WaitForSeconds(1.5f);
                    StartCoroutine(SwitchToPlayerTurn());
                    yield break;
                }

                var allVals = diceRoller.GetAllValues();
                var keepIndices = ai.DecideDiceToKeep(allVals, TurnScore, AITotal, PlayerTotal);
                for (int i = 0; i < diceRoller.Dice.Count; i++)
                    diceRoller.Dice[i].SetHeld(keepIndices.Contains(i));

                var heldVals = GetHeldValues();
                var scored = FarkleScorer.Calculate(heldVals);
                TurnScore += scored.Score;
                ui.ShowMessage($"AI keeps [{string.Join(",", heldVals)}] → +{scored.Score}. Turn: {TurnScore}");
                yield return new WaitForSeconds(1.2f);

                MarkHeldAsScored();

                if (diceRoller.Dice.TrueForAll(d => d.IsHeld))
                {
                    diceRoller.InitDice(6);
                }

                if (ai.ShouldBank(TurnScore, AITotal, PlayerTotal, winScore))
                {
                    AITotal += TurnScore;
                    ui.ShowMessage($"AI banks {TurnScore}! AI Total: {AITotal}");
                    TurnScore = 0;
                    yield return new WaitForSeconds(1.5f);
                    if (AITotal >= winScore) { EndGame(false); yield break; }
                    StartCoroutine(SwitchToPlayerTurn());
                    yield break;
                }

                ui.UpdateUI();
                yield return new WaitForSeconds(0.8f);
            }
        }

        private IEnumerator SwitchToPlayerTurn()
        {
            IsPlayerTurn = true;
            TurnScore = 0;
            diceRoller.InitDice(6);
            Phase = FarklePhase.Rolling;
            ui.UpdateUI();
            ui.ShowMessage("Your turn! Roll the dice.");
            ui.SetInputEnabled(true);
            yield break;
        }

        // ── Helpers ───────────────────────────────────────────────────

        private List<int> GetHeldValues()
        {
            var vals = new List<int>();
            foreach (Die d in diceRoller.Dice) if (d.IsHeld) vals.Add(d.Value);
            return vals;
        }

        private List<int> GetUnheldValues()
        {
            var vals = new List<int>();
            foreach (Die d in diceRoller.Dice) if (!d.IsHeld) vals.Add(d.Value);
            return vals;
        }

        private void MarkHeldAsScored()
        {
            foreach (Die d in diceRoller.Dice)
                if (d.IsHeld) d.gameObject.SetActive(false);
        }

        private void EndGame(bool playerWon)
        {
            Phase = FarklePhase.GameOver;
            ui.ShowGameOver(playerWon, PlayerTotal, AITotal);
        }
    }
}
