using UnityEngine;

public class GameUI : MonoBehaviour
{
    public ScoreTextController scoreTextPlayer1, scoreTextPlayer2;
    public GameObject menuObject;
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
        menuObject.SetActive(false);
        ball.Serve();
    }


}
