using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// A full-screen image used for fades: the wake-up blink at the start,
// and the fade to white when the player escapes.
[RequireComponent(typeof(Image))]
public class ScreenFader : MonoBehaviour
{
    [SerializeField] private float fadeToWhiteDuration = 1.5f;

    private Image image;
    private Coroutine current;

    private void Awake()
    {
        image = GetComponent<Image>();
        image.raycastTarget = false; // never block button clicks
    }

    public void SetColor(Color color)
    {
        image.color = color;
    }

    // Fades from one color to another over 'duration' seconds.
    // Other scripts can 'yield return' this to wait for it to finish.
    public IEnumerator Fade(Color from, Color to, float duration)
    {
        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            image.color = Color.Lerp(from, to, t / duration);
            yield return null;
        }
        image.color = to;
    }

    // Hook to GameManager's On Win event.
    public void FadeToWhite()
    {
        if (current != null) StopCoroutine(current);
        Color from = new Color(1f, 1f, 1f, 0f);
        current = StartCoroutine(Fade(from, Color.white, fadeToWhiteDuration));
    }
}
