using TMPro;
using UnityEngine;

public class GameUIController : MonoBehaviour
{
    public ScoreTextController scoreTextPlayer1, scoreTextPlayer2;
    public GameObject gameMenu;
    public TextMeshProUGUI winText;
    public BallController ball;

    public void UpdateScoreBoard(int scorePlayer1, int scorePlayer2)
    {
        UpdateScores(scorePlayer1, scorePlayer2);
    }

    private void UpdateScores(int score1, int score2)
    {
        scoreTextPlayer1.SetScore(score1);
        scoreTextPlayer2.SetScore(score2);

    }

    public void OnStartGameButtonClicked()
    {
        gameMenu.SetActive(false);
        UpdateScoreBoard(0, 0);
        ball.ResetBall();
        ball.Serve();
    }

    public void OnGameWins(int winnerId)
    {
        gameMenu.SetActive(true);
        winText.text = $"Player {winnerId} wins!";
    }


}
