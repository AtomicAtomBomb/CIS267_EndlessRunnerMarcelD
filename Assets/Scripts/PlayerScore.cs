using TMPro;
using UnityEngine;
using System.Collections.Generic;

public class PlayerScore : MonoBehaviour
{
    private int playerScore;
    public TMP_Text guiScore;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerScore = 0;
        PlayerPrefs.SetInt("FinalScore", 0);
        setGUIPlayerScore();
    }

    public int getScore()
    {
        return playerScore;
    }

    public void setPlayerScore(int val)
    {
        playerScore += val;
        PlayerPrefs.SetInt("FinalScore", playerScore);
        setGUIPlayerScore();
    }

    public void setGUIPlayerScore()
    {
        guiScore.text = "Score: ";
        guiScore.text += playerScore.ToString();
    }

    public void SaveToLeaderboard()
    {
        if (playerScore <= 0) return;

        List<int> scores = new List<int>
    {
        PlayerPrefs.GetInt("Score1", 0),
        PlayerPrefs.GetInt("Score2", 0),
        PlayerPrefs.GetInt("Score3", 0),
        PlayerPrefs.GetInt("Score4", 0),
        PlayerPrefs.GetInt("Score5", 0),
        playerScore
    };

        scores.Sort();
        scores.Reverse();

        PlayerPrefs.SetInt("Score1", scores[0]);
        PlayerPrefs.SetInt("Score2", scores[1]);
        PlayerPrefs.SetInt("Score3", scores[2]);
        PlayerPrefs.SetInt("Score4", scores[3]);
        PlayerPrefs.SetInt("Score5", scores[4]);
        PlayerPrefs.Save();
    }
}
