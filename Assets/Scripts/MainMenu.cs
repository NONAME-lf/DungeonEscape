using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void StartGame()
    {
        GameState.Reset();
        SceneManager.LoadScene("Room1");
    }

    public void ShowAbout()
    {
        SceneManager.LoadScene("AboutScene");
    }

    public void QuitGame()
    {
        Debug.Log("Вихід з гри");
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
}