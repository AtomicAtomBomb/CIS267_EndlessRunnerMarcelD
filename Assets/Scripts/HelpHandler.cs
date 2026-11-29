using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class HelpHandler : MonoBehaviour
{
    public GameObject menu;

    public void loadMenu()
    {
        DontDestroyOnLoad(this.gameObject);
        menu.SetActive(false);
        SceneManager.LoadScene("MainMenu");
    }
}
