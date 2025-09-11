using UnityEngine;

public class GameManager : MonoBehaviour
{
    int scorePlayer1, scorePlayer2;
    

    public GameUIController gameUI;

    /*
    public void OnScoreZoneReached(int zoneId)
    {
        if (zoneId == 1)
            scorePlayer1++;
        if (zoneId ==2)
            scorePlayer2++;
              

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
       
    }

    */

    public void SetScores(string zoneTag)
    {
        if (zoneTag == "LeftZone")
            scorePlayer1++;
        if (zoneTag == "RightZone")
            scorePlayer2++;

        gameUI.UpdateScoreBoard(scorePlayer1, scorePlayer2);
    }

    
}
