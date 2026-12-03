using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

namespace DiceGames.UI
{
    /// <summary>
    /// Main menu controller. Assign buttons in the Inspector.
    /// Scene names must match Build Settings entries.
    /// </summary>
    public class MainMenuManager : MonoBehaviour
    {
        [SerializeField] private Button farkleButton;
        [SerializeField] private Button dicePokerButton;
        [SerializeField] private Button quitButton;

        private void Start()
        {
            farkleButton.onClick.AddListener(() => SceneManager.LoadScene("FarkleScene"));
            dicePokerButton.onClick.AddListener(() => SceneManager.LoadScene("DicePokerScene"));
            quitButton.onClick.AddListener(Application.Quit);
        }
    }
}
