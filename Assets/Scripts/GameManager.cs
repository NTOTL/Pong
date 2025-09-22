using UnityEngine;

public class GameManager : MonoBehaviour
{
    int scorePlayer1, scorePlayer2;
    int winScore = 4;    
    public GameUIController gameUI;
    public BallController ball;

    /*
    public void OnScoreZoneReached(int zoneId)
    {
        if (zoneId == 1)
            scorePlayer1++;
        if (zoneId ==2)
            scorePlayer2++; 
    }
*/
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

        SetScores(zoneTag);
    }
    

    public void StartGame()
    {
        scorePlayer1 = 0;
        scorePlayer2 = 0;
        gameUI.UpdateScoreBoard(scorePlayer1, scorePlayer2);
        ball.ResetBall();
        //ball.SendMessage("Serve", 5f, SendMessageOptions.RequireReceiver);
        ball.Invoke("Serve", 2);
    }

    public void SetScores(string zoneTag)
    {
        if (zoneTag == "LeftZone")
            scorePlayer2++;
        if (zoneTag == "RightZone")
            scorePlayer1++;

        gameUI.UpdateScoreBoard(scorePlayer1, scorePlayer2);
    }

    public bool CheckWin()
    {
        int winnerId = scorePlayer1==winScore? 1 : scorePlayer2 == winScore? 2 : 0;

        if (winnerId != 0 )
        {
            gameUI.OnGameWins(winnerId);
            return true;
        }
        return false;
    }    
}
