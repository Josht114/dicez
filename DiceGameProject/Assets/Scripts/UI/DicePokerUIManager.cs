using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DiceGames.DicePoker;

namespace DiceGames.UI
{
    public class DicePokerUIManager : MonoBehaviour
    {
        [Header("Labels")]
        [SerializeField] private TextMeshProUGUI playerHandText;
        [SerializeField] private TextMeshProUGUI aiHandText;
        [SerializeField] private TextMeshProUGUI winsText;
        [SerializeField] private TextMeshProUGUI messageText;
        [SerializeField] private TextMeshProUGUI rerollsText;

        [Header("Buttons")]
        [SerializeField] private Button rollButton;
        [SerializeField] private Button standButton;

        [Header("Panels")]
        [SerializeField] private GameObject gameOverPanel;
        [SerializeField] private TextMeshProUGUI gameOverText;
        [SerializeField] private Button playAgainButton;

        private DicePokerGameManager gm;

        private void Start()
        {
            gm = DicePokerGameManager.Instance;
            rollButton.onClick.AddListener(gm.PlayerRoll);
            standButton.onClick.AddListener(gm.PlayerStand);
            if (playAgainButton) playAgainButton.onClick.AddListener(() =>
                UnityEngine.SceneManagement.SceneManager.LoadScene(
                    UnityEngine.SceneManagement.SceneManager.GetActiveScene().name));
            gameOverPanel.SetActive(false);
        }

        public void UpdateUI()
        {
            winsText.text    = $"You {gm.PlayerWins} — {gm.AIWins} AI";
            rerollsText.text = $"Rerolls: {gm.RerollsLeft}";
            bool canAct = gm.Phase == PokerPhase.PlayerRoll || gm.Phase == PokerPhase.PlayerReroll;
            rollButton.interactable  = canAct;
            standButton.interactable = gm.Phase == PokerPhase.PlayerReroll;
        }

        public void ShowMessage(string msg) => messageText.text = msg;

        public void ShowResult(string playerHand, string aiHand, string result)
        {
            playerHandText.text = $"Your hand: {playerHand}";
            aiHandText.text     = $"AI hand:   {aiHand}";
            messageText.text    = result;
        }

        public void SetInputEnabled(bool enabled)
        {
            rollButton.interactable  = enabled;
            standButton.interactable = enabled && gm.Phase == PokerPhase.PlayerReroll;
        }

        public void ShowGameOver(bool playerWon)
        {
            gameOverPanel.SetActive(true);
            gameOverText.text = playerWon ? "You win the match!" : "The AI wins the match.";
        }
    }
}
