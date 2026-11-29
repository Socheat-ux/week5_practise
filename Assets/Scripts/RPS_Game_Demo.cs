using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// ONE-SCRIPT DEMO
// 1. Put this file in Assets/Scripts
// 2. In an empty scene: GameObject > Create Empty, then Add Component > RPSDemo
// 3. Press Play. The script builds Menu, How to Play, Game and Game Over screens by itself.
public class RPSDemo : MonoBehaviour
{
    [SerializeField] private int scoreToWin = 3;

    private GameObject menuPanel, howPanel, gamePanel, overPanel;
    private TextMeshProUGUI roundText, playerText, cpuText, resultText, overTitle, overScore;
    private Button[] choiceButtons = new Button[3];

    private int playerScore, cpuScore, round;
    private readonly string[] names = { "Rock", "Paper", "Scissors" };

    private readonly Color bgColor     = new Color(0.13f, 0.15f, 0.19f);
    private readonly Color yellow      = new Color(1f, 0.84f, 0.31f);
    private readonly Color darkText    = new Color(0.1f, 0.1f, 0.1f);
    private readonly Color overlayBlue = new Color(0.12f, 0.2f, 0.35f, 0.97f);

    private void Start()
    {
        if (Camera.main != null)
        {
            Camera.main.clearFlags = CameraClearFlags.SolidColor;
            Camera.main.backgroundColor = bgColor;
        }

        EnsureEventSystem();
        Transform canvas = CreateCanvas();

        BuildMenu(canvas);
        BuildGame(canvas);
        BuildGameOver(canvas);
        BuildHowToPlay(canvas);   // last, so it draws on top

        ShowOnly(menuPanel);
    }

    // ---------------- Screens ----------------

    private void BuildMenu(Transform canvas)
    {
        menuPanel = Panel(canvas, "MenuPanel", bgColor);
        Label(menuPanel.transform, "ROCK-PAPER-SCISSORS", 96, new Vector2(0, 260), new Vector2(1600, 150), yellow);
        MakeButton(menuPanel.transform, "Play", new Vector2(0, 20), new Vector2(420, 110), StartGame);
        MakeButton(menuPanel.transform, "How to Play", new Vector2(0, -130), new Vector2(420, 110), () => howPanel.SetActive(true));
    }

    private void BuildHowToPlay(Transform canvas)
    {
        howPanel = Panel(canvas, "HowToPlayPanel", overlayBlue);
        Label(howPanel.transform, "How to Play", 80, new Vector2(0, 280), new Vector2(1200, 120), yellow);
        Label(howPanel.transform,
            "Rock beats Scissors\nScissors beats Paper\nPaper beats Rock\n\nFirst to " + scoreToWin + " wins!",
            48, new Vector2(0, 30), new Vector2(1200, 380), Color.white);
        MakeButton(howPanel.transform, "Close", new Vector2(0, -280), new Vector2(320, 100), () => howPanel.SetActive(false));
    }

    private void BuildGame(Transform canvas)
    {
        gamePanel = Panel(canvas, "GamePanel", bgColor);
        Transform p = gamePanel.transform;

        Label(p, "Rock Paper Scissors Game", 72, new Vector2(0, 440), new Vector2(1600, 110), yellow);
        Label(p, "Choose your weapon!", 46, new Vector2(0, 350), new Vector2(1000, 70), Color.white);

        for (int i = 0; i < 3; i++)
        {
            int choice = i; // copy for the button callback
            choiceButtons[i] = MakeButton(p, names[i], new Vector2(-400 + 400 * i, 160), new Vector2(320, 200), () => PlayRound(choice), 52);
        }

        roundText  = Label(p, "Round: 0", 44, new Vector2(0, -10), new Vector2(600, 70), Color.white);
        playerText = Label(p, "Player\n0", 52, new Vector2(-260, -140), new Vector2(320, 150), Color.white);
        Label(p, "vs", 44, new Vector2(0, -140), new Vector2(120, 70), Color.white);
        cpuText    = Label(p, "CPU\n0", 52, new Vector2(260, -140), new Vector2(320, 150), Color.white);
        resultText = Label(p, "", 44, new Vector2(0, -290), new Vector2(1700, 90), yellow);

        MakeButton(p, "Reset", new Vector2(-180, -420), new Vector2(300, 90), StartGame, 40);
        MakeButton(p, "Menu", new Vector2(180, -420), new Vector2(300, 90), GoToMenu, 40);
    }

    private void BuildGameOver(Transform canvas)
    {
        overPanel = Panel(canvas, "GameOverPanel", overlayBlue);
        overTitle = Label(overPanel.transform, "", 110, new Vector2(0, 220), new Vector2(1400, 160), Color.white);
        overScore = Label(overPanel.transform, "", 56, new Vector2(0, 60), new Vector2(1400, 100), Color.white);
        MakeButton(overPanel.transform, "Restart", new Vector2(-220, -140), new Vector2(360, 100), StartGame);
        MakeButton(overPanel.transform, "Main Menu", new Vector2(220, -140), new Vector2(360, 100), GoToMenu);
    }

    // ---------------- Game logic ----------------

    private void StartGame()
    {
        CancelInvoke();
        playerScore = cpuScore = round = 0;
        UpdateGameUI("Choose your weapon!");
        SetChoiceButtons(true);
        ShowOnly(gamePanel);
    }

    private void PlayRound(int player)
    {
        int cpu = Random.Range(0, 3);
        round++;

        string message;
        if (player == cpu)
        {
            message = "Both chose " + names[player] + " - Draw!";
        }
        else if ((player + 2) % 3 == cpu) // Rock>Scissors, Paper>Rock, Scissors>Paper
        {
            playerScore++;
            message = names[player] + " beats " + names[cpu] + " - You win the round!";
        }
        else
        {
            cpuScore++;
            message = names[cpu] + " beats " + names[player] + " - CPU wins the round!";
        }

        UpdateGameUI(message);

        if (playerScore >= scoreToWin || cpuScore >= scoreToWin)
        {
            SetChoiceButtons(false);
            Invoke(nameof(ShowGameOver), 1.2f);
        }
    }

    private void ShowGameOver()
    {
        bool won = playerScore > cpuScore;
        overTitle.text  = won ? "You Won!" : "You Lost!";
        overTitle.color = won ? new Color(0.45f, 0.9f, 0.45f) : new Color(1f, 0.5f, 0.45f);
        overScore.text  = "Final Score   Player " + playerScore + " - " + cpuScore + " CPU";
        ShowOnly(overPanel);
    }

    private void GoToMenu()
    {
        CancelInvoke();
        ShowOnly(menuPanel);
    }

    private void UpdateGameUI(string message)
    {
        roundText.text  = "Round: " + round;
        playerText.text = "Player\n" + playerScore;
        cpuText.text    = "CPU\n" + cpuScore;
        resultText.text = message;
    }

    private void SetChoiceButtons(bool on)
    {
        foreach (Button b in choiceButtons) b.interactable = on;
    }

    private void ShowOnly(GameObject panel)
    {
        menuPanel.SetActive(panel == menuPanel);
        gamePanel.SetActive(panel == gamePanel);
        overPanel.SetActive(panel == overPanel);
        howPanel.SetActive(false);
    }

    // ---------------- UI helpers ----------------

    private void EnsureEventSystem()
    {
        if (FindAnyObjectByType<EventSystem>() != null) return;
        var es = new GameObject("EventSystem", typeof(EventSystem));
#if ENABLE_INPUT_SYSTEM
        es.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
#else
        es.AddComponent<StandaloneInputModule>();
#endif
    }

    private Transform CreateCanvas()
    {
        var go = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        go.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = go.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;
        return go.transform;
    }

    private GameObject Panel(Transform parent, string name, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        go.GetComponent<Image>().color = color;
        return go;
    }

    private TextMeshProUGUI Label(Transform parent, string text, float size, Vector2 pos, Vector2 box, Color color)
    {
        var go = new GameObject("Text", typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var rt = (RectTransform)go.transform;
        rt.anchoredPosition = pos;
        rt.sizeDelta = box;
        var t = go.AddComponent<TextMeshProUGUI>();
        t.text = text;
        t.fontSize = size;
        t.color = color;
        t.alignment = TextAlignmentOptions.Center;
        t.raycastTarget = false;
        return t;
    }

    private Button MakeButton(Transform parent, string label, Vector2 pos, Vector2 size, UnityAction onClick, float fontSize = 44)
    {
        var go = new GameObject(label + "Button", typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        var rt = (RectTransform)go.transform;
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;

        var img = go.GetComponent<Image>();
        img.color = yellow;

        var button = go.GetComponent<Button>();
        button.targetGraphic = img;
        button.onClick.AddListener(onClick);

        Label(go.transform, label, fontSize, Vector2.zero, size, darkText);
        return button;
    }
}
