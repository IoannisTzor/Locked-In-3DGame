using UnityEngine;
using UnityEngine.InputSystem;

// Esc pauses and resumes the game. Freezes the timer and everything else (Time.timeScale = 0),
// pauses all audio, and shows the pause panel with Resume and Quit.
// Esc won't open the pause menu while inspecting an item or using the keypad,
// because Esc closes those instead.
public class PauseMenu : MonoBehaviour
{
    [SerializeField] private PlayerInteractor player;
    [SerializeField] private GameObject pausePanel;

    public static bool IsPaused { get; private set; }

    private void Awake()
    {
        IsPaused = false;
        pausePanel.SetActive(false);
    }

    private void Update()
    {
        if (Keyboard.current == null || !Keyboard.current.escapeKey.wasPressedThisFrame) return;

        if (IsPaused)
        {
            Resume();
        }
        else if (!player.IsBusy && !player.BusyChangedThisFrame)
        {
            Pause();
        }
    }

    public void Pause()
    {
        IsPaused = true;
        Time.timeScale = 0f;
        AudioListener.pause = true;
        player.SetBusy(true);

        pausePanel.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    // Hook the Resume button to this.
    public void Resume()
    {
        IsPaused = false;
        Time.timeScale = 1f;
        AudioListener.pause = false;
        player.SetBusy(false);

        pausePanel.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Hook the Quit button to this.
    public void Quit()
    {
        ResetPauseState();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void OnDestroy()
    {
        // Safety net: never leave the game frozen when this scene unloads.
        if (IsPaused) ResetPauseState();
    }

    private void ResetPauseState()
    {
        IsPaused = false;
        Time.timeScale = 1f;
        AudioListener.pause = false;
    }
}
