using UnityEngine;

public class ScoreData : MonoBehaviour
{
    [SerializeField]
    private int scoreValue;

    public int getScoreValue()
    {
        return scoreValue;
    }
}
