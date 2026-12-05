using System.Collections;
using UnityEngine;

// Plays a random thunder sound every so often, with an optional lightning flash.
[RequireComponent(typeof(AudioSource))]
public class ThunderAmbience : MonoBehaviour
{
    [SerializeField] private AudioClip[] thunderClips;
    [SerializeField] private float minDelay = 15f;
    [SerializeField] private float maxDelay = 40f;

    [Header("Lightning Flash (optional)")]
    [Tooltip("A light outside the window. Leave empty for no flash.")]
    [SerializeField] private Light flashLight;
    [SerializeField] private float flashIntensity = 4f;

    private AudioSource source;

    private void Awake()
    {
        source = GetComponent<AudioSource>();
        source.playOnAwake = false;
        if (flashLight != null) flashLight.enabled = false;
    }

    private IEnumerator Start()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(minDelay, maxDelay));

            if (flashLight != null) yield return Flash();

            if (thunderClips.Length > 0)
            {
                source.PlayOneShot(thunderClips[Random.Range(0, thunderClips.Length)]);
            }
        }
    }

    // Two quick flashes, like real lightning. Thunder follows right after.
    private IEnumerator Flash()
    {
        flashLight.intensity = flashIntensity;
        for (int i = 0; i < 2; i++)
        {
            flashLight.enabled = true;
            yield return new WaitForSeconds(0.07f);
            flashLight.enabled = false;
            yield return new WaitForSeconds(0.1f);
        }
        yield return new WaitForSeconds(0.4f);
    }
}
