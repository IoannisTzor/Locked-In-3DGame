using UnityEngine;
using UnityEngine.SceneManagement;

// Main menu buttons: Play and Quit.
public class MainMenu : MonoBehaviour
{
    [Tooltip("Exact name of your game scene (as shown in the Project window).")]
    [SerializeField] private string gameSceneName = "Game";

    private void Start()
    {
        // Make sure nothing is left frozen or muted, and the mouse is usable.
        Time.timeScale = 1f;
        AudioListener.pause = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void Play()
    {
        SceneManager.LoadScene(gameSceneName);
    }

    public void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
