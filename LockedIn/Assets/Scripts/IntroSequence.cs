using System.Collections;
using UnityEngine;
using UnityEngine.Events;

// Plays the opening of the game:
// 1. Black screen, then a "waking up" blink as the screen fades in.
// 2. Shows the intro lines one by one ("Where am I...?").
// 3. Shows the objective and starts the timer.
public class IntroSequence : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private ScreenFader fader;
    [SerializeField] private PlayerInteractor player;
    [SerializeField] private GameTimer timer;
    [SerializeField] private GameObject timerLabel;

    [Header("Wake-up Blink")]
    [SerializeField] private float startDelay = 1f;
    [SerializeField] private float blinkDuration = 0.6f;

    [Header("Text")]
    [SerializeField] private string[] introLines =
    {
        "Where am I...?",
        "The door is locked.",
        "I need to find a way out."
    };
    [SerializeField] private float lineDuration = 2.5f;
    [SerializeField] private string objectiveMessage = "Escape before time runs out!";

    [Header("Events")]
    public UnityEvent onIntroFinished;

    private IEnumerator Start()
    {
        // Freeze everything until the player "wakes up".
        player.SetBusy(true);
        timer.enabled = false;
        if (timerLabel != null) timerLabel.SetActive(false);
        fader.SetColor(Color.black);

        yield return new WaitForSeconds(startDelay);

        // Blink: eyes half open, close again, then open fully.
        Color black = Color.black;
        Color half = new Color(0f, 0f, 0f, 0.5f);
        Color clear = new Color(0f, 0f, 0f, 0f);

        yield return fader.Fade(black, half, blinkDuration);
        yield return fader.Fade(half, black, blinkDuration * 0.5f);
        yield return fader.Fade(black, clear, blinkDuration * 1.5f);

        // Let the player look around and move while the thoughts appear.
        player.SetBusy(false);

        foreach (string line in introLines)
        {
            MessageDisplay.Show(line);
            yield return new WaitForSeconds(lineDuration);
        }

        // Start the countdown.
        if (timerLabel != null) timerLabel.SetActive(true);
        timer.enabled = true;
        MessageDisplay.Show(objectiveMessage);
        onIntroFinished?.Invoke();
    }
}
