
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

// One UIManager per scene. Only assign the fields that exist in that scene;
// everything is null-checked, so unused fields can stay empty.
public class UIManager : MonoBehaviour
{
    [Header("Menu Scene")]
    [SerializeField] private GameObject howToPlayPanel;

    [Header("Game Scene - Text")]
    [SerializeField] private TMP_Text roundText;
    [SerializeField] private TMP_Text playerScoreText;
    [SerializeField] private TMP_Text cpuScoreText;
    [SerializeField] private TMP_Text resultText;

    [Header("Game Scene - Choices")]
    [SerializeField] private Button[] choiceButtons;
    [SerializeField] private Image playerChoiceImage;
    [SerializeField] private Image cpuChoiceImage;
    [SerializeField] private Sprite[] choiceSprites;

    [Header("Game Over Scene")]
    [SerializeField] private TMP_Text finalScoreText;
    [SerializeField] private TMP_Text winnerText;
    [SerializeField] private Color winColor = new Color(0.4f, 0.9f, 0.4f);
    [SerializeField] private Color loseColor = new Color(0.95f, 0.45f, 0.4f);

    private void Start()
    {
        if (howToPlayPanel != null)
            howToPlayPanel.SetActive(false);

        if (finalScoreText != null || winnerText != null)
            ShowGameOver();
    }

    // ---------- Menu ----------
    public void OpenHowToPlay()
    {
        if (howToPlayPanel != null)
            howToPlayPanel.SetActive(true);
    }

    public void CloseHowToPlay()
    {
        if (howToPlayPanel != null)
            howToPlayPanel.SetActive(false);
    }

    // Start the game
    public void PlayGame()
    {
        SceneManager.LoadScene("GameScene");
    }

    // ---------- Game ----------
    public void UpdateRound(int round)
    {
        if (roundText != null)
            roundText.text = $"Round: {round}";
    }

    public void UpdateScores(int player, int cpu)
    {
        if (playerScoreText != null)
            playerScoreText.text = $"Player\n{player}";

        if (cpuScoreText != null)
            cpuScoreText.text = $"CPU\n{cpu}";
    }

    public void ShowResult(string message)
    {
        if (resultText != null)
            resultText.text = message;
    }

    public void ShowChoices(GameManager.Choice player, GameManager.Choice cpu)
    {
        SetChoiceImage(playerChoiceImage, (int)player);
        SetChoiceImage(cpuChoiceImage, (int)cpu);
    }

    public void ClearChoices()
    {
        if (playerChoiceImage != null)
            playerChoiceImage.enabled = false;

        if (cpuChoiceImage != null)
            cpuChoiceImage.enabled = false;
    }

    public void SetChoiceButtonsInteractable(bool value)
    {
        if (choiceButtons == null)
            return;

        foreach (Button b in choiceButtons)
        {
            if (b != null)
                b.interactable = value;
        }
    }

    private void SetChoiceImage(Image img, int index)
    {
        if (img == null || choiceSprites == null ||
            index < 0 || index >= choiceSprites.Length)
            return;

        img.sprite = choiceSprites[index];
        img.enabled = true;
    }

    // ---------- Game Over ----------
    private void ShowGameOver()
    {
        int p = GameManager.FinalPlayerScore;
        int c = GameManager.FinalCpuScore;
        bool won = GameManager.PlayerWonMatch;

        if (finalScoreText != null)
            finalScoreText.text = $"Final Score\nPlayer {p} - {c} CPU";

        if (winnerText != null)
        {
            winnerText.text = won ? "You Won!" : "You Lost!";
            winnerText.color = won ? winColor : loseColor;
        }
    }
}
