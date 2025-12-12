using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void StartGame()
    {
        SceneManager.LoadScene("SampleScene"); // name of your main gameplay scene
    }

    public void ExitGame()
    {
        Application.Quit();
        Debug.Log("Game Closed"); // visible in editor only
    }
}
