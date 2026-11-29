using System.Collections;
using UnityEngine;

// Lives in GameScene. Handles the Rock-Paper-Scissors rules, rounds and scores.
// Final results are stored in static fields so GameOverScene can read them.
public class GameManager : MonoBehaviour
{
    public enum Choice { Rock = 0, Paper = 1, Scissors = 2 }
    public enum RoundResult { Win, Lose, Draw }

    [Header("Rules")]
    [Tooltip("First to this many wins ends the match.")]
    [SerializeField] private int scoreToWin = 3;
    [Tooltip("Seconds to wait before loading GameOverScene.")]
    [SerializeField] private float gameOverDelay = 1.5f;

    [Header("References")]
    [SerializeField] private UIManager ui;
    [SerializeField] private SceneController sceneController;

    [Header("Audio (optional)")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip winClip;
    [SerializeField] private AudioClip loseClip;
    [SerializeField] private AudioClip drawClip;

    // Results carried over to GameOverScene
    public static int FinalPlayerScore { get; private set; }
    public static int FinalCpuScore { get; private set; }
    public static bool PlayerWonMatch { get; private set; }

    private int playerScore;
    private int cpuScore;
    private int round;
    private bool matchOver;

    private void Start()
    {
        ResetGame();
    }

    // --- Button hooks (Rock = 0, Paper = 1, Scissors = 2) ---
    public void ChooseRock()     => PlayRound(Choice.Rock);
    public void ChoosePaper()    => PlayRound(Choice.Paper);
    public void ChooseScissors() => PlayRound(Choice.Scissors);

    public void PlayRound(Choice player)
    {
        if (matchOver) return;

        Choice cpu = (Choice)Random.Range(0, 3);
        RoundResult result = GetResult(player, cpu);

        round++;
        if (result == RoundResult.Win) playerScore++;
        else if (result == RoundResult.Lose) cpuScore++;

        PlaySound(result);

        if (ui != null)
        {
            ui.ShowChoices(player, cpu);
            ui.UpdateRound(round);
            ui.UpdateScores(playerScore, cpuScore);
            ui.ShowResult(BuildMessage(player, cpu, result));
        }

        if (playerScore >= scoreToWin || cpuScore >= scoreToWin)
            EndMatch();
    }

    public static RoundResult GetResult(Choice player, Choice cpu)
    {
        if (player == cpu) return RoundResult.Draw;

        bool playerWins =
            (player == Choice.Rock     && cpu == Choice.Scissors) ||
            (player == Choice.Paper    && cpu == Choice.Rock) ||
            (player == Choice.Scissors && cpu == Choice.Paper);

        return playerWins ? RoundResult.Win : RoundResult.Lose;
    }

    private string BuildMessage(Choice player, Choice cpu, RoundResult result)
    {
        switch (result)
        {
            case RoundResult.Win:  return $"{player} beats {cpu} — You win this round!";
            case RoundResult.Lose: return $"{cpu} beats {player} — CPU wins this round!";
            default:               return $"Both chose {player} — It's a draw!";
        }
    }

    private void EndMatch()
    {
        matchOver = true;
        FinalPlayerScore = playerScore;
        FinalCpuScore = cpuScore;
        PlayerWonMatch = playerScore > cpuScore;

        if (ui != null) ui.SetChoiceButtonsInteractable(false);
        StartCoroutine(GoToGameOver());
    }

    private IEnumerator GoToGameOver()
    {
        yield return new WaitForSeconds(gameOverDelay);
        if (sceneController != null) sceneController.LoadGameOver();
        else SceneController.Load(SceneController.GameOverScene);
    }

    // Hooked to the Reset button
    public void ResetGame()
    {
        StopAllCoroutines();
        playerScore = 0;
        cpuScore = 0;
        round = 0;
        matchOver = false;

        if (ui != null)
        {
            ui.UpdateRound(round);
            ui.UpdateScores(playerScore, cpuScore);
            ui.ShowResult("Choose your weapon!");
            ui.ClearChoices();
            ui.SetChoiceButtonsInteractable(true);
        }
    }

    private void PlaySound(RoundResult result)
    {
        if (audioSource == null) return;
        AudioClip clip = result == RoundResult.Win ? winClip
                       : result == RoundResult.Lose ? loseClip
                       : drawClip;
        if (clip != null) audioSource.PlayOneShot(clip);
    }
}
