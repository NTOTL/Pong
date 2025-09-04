using UnityEngine;

public class GameManager : MonoBehaviour
{
    int scorePlayer1, scorePlayer2;
    public ScoreTextController scoreTextLeft, scoreTextRight;

    public void OnScoreZoneReached(int zoneId)
    {
        if (zoneId == 1)
            scorePlayer1++;
        if (zoneId ==2)
            scorePlayer2++;

        UpdateScores();

    }

    public void OnScoreZoneReached(string zoneTag)
    {
        if (zoneTag == "LeftZone")
        {
            scorePlayer2++;
        }
        if (zoneTag == "RightZone")
        {
            scorePlayer1++;
        }

        UpdateScores();
    }

    public void SetScores(string zoneTag)
    {
        if (zoneTag == "LeftZone")
            scorePlayer1++;
        if (zoneTag == "RightZone")
            scorePlayer2++;

        UpdateScoreBoard();
    }

    private void UpdateScoreBoard()
    {
        scoreTextLeft.SetScore(scorePlayer1);
        scoreTextRight.SetScore(scorePlayer2);
    }

    private void UpdateScores()
    {
        scoreTextLeft.SetScore(scorePlayer1);
        scoreTextRight.SetScore(scorePlayer2);

    }
}
