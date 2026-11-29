using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class HighScoreHandler : MonoBehaviour
{
    public GameObject menu;
    public TMP_Text leaderBoardText;

    private void Start()
    {
        leaderBoardText.text =
            "1st: " + PlayerPrefs.GetInt("Score1", 0) + "\n" +
            "2nd: " + PlayerPrefs.GetInt("Score2", 0) + "\n" +
            "3rd: " + PlayerPrefs.GetInt("Score3", 0) + "\n" +
            "4th: " + PlayerPrefs.GetInt("Score4", 0) + "\n" +
            "5th: " + PlayerPrefs.GetInt("Score5", 0);
        leaderBoardText.color = Color.red;
    }



    public void loadMenu()
    {
        DontDestroyOnLoad(this.gameObject);
        menu.SetActive(false);
        SceneManager.LoadScene("MainMenu");
    }
}
