using UnityEngine;

// Plays one-off sound effects from any UnityEvent (On Inspected, On Picked Up, On Unlocked...).
// In the event, pick SoundEffects > PlaySound (AudioClip) and drag a sound file into the slot.
[RequireComponent(typeof(AudioSource))]
public class SoundEffects : MonoBehaviour
{
    private AudioSource source;

    private void Awake()
    {
        source = GetComponent<AudioSource>();
        source.playOnAwake = false;
    }

    public void PlaySound(AudioClip clip)
    {
        if (clip != null) source.PlayOneShot(clip);
    }
}
