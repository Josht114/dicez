using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DiceGames.Farkle;

namespace DiceGames.UI
{
    /// <summary>
    /// Manages all UI elements for the Farkle scene.
    /// Hook up references in the Inspector.
    /// </summary>
    public class FarkleUIManager : MonoBehaviour
    {
        [Header("Score Labels")]
        [SerializeField] private TextMeshProUGUI playerScoreText;
        [SerializeField] private TextMeshProUGUI aiScoreText;
        [SerializeField] private TextMeshProUGUI turnScoreText;
        [SerializeField] private TextMeshProUGUI messageText;
        [SerializeField] private TextMeshProUGUI phaseText;

        [Header("Buttons")]
        [SerializeField] private Button rollButton;
        [SerializeField] private Button bankButton;

        [Header("Panels")]
        [SerializeField] private GameObject gameOverPanel;
        [SerializeField] private TextMeshProUGUI gameOverText;
        [SerializeField] private Button playAgainButton;

        private FarkleGameManager gm;

        private void Start()
        {
            gm = FarkleGameManager.Instance;
            rollButton.onClick.AddListener(gm.PlayerRoll);
            bankButton.onClick.AddListener(gm.PlayerBank);
            if (playAgainButton) playAgainButton.onClick.AddListener(() =>
                UnityEngine.SceneManagement.SceneManager.LoadScene(
                    UnityEngine.SceneManagement.SceneManager.GetActiveScene().name));
            gameOverPanel.SetActive(false);
        }

        public void UpdateUI()
        {
            playerScoreText.text = $"YOU\n{gm.PlayerTotal:N0}";
            aiScoreText.text     = $"AI\n{gm.AITotal:N0}";
            turnScoreText.text   = $"Turn: {gm.TurnScore:N0}";
            phaseText.text       = gm.IsPlayerTurn ? "Your Turn" : "AI Turn";

            bool playerCanAct = gm.IsPlayerTurn && gm.Phase != FarklePhase.GameOver;
            rollButton.interactable = playerCanAct;
            bankButton.interactable = playerCanAct && gm.TurnScore > 0;
        }

        public void ShowMessage(string msg) => messageText.text = msg;

        public void SetInputEnabled(bool enabled)
        {
            rollButton.interactable = enabled && gm.IsPlayerTurn;
            bankButton.interactable = enabled && gm.IsPlayerTurn && gm.TurnScore > 0;
        }

        public void ShowGameOver(bool playerWon, int playerScore, int aiScore)
        {
            gameOverPanel.SetActive(true);
            gameOverText.text = playerWon
                ? $"You Win!\nFinal score: {playerScore:N0}"
                : $"AI Wins!\nAI score: {aiScore:N0}";
        }
    }
}
