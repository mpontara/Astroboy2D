using UnityEngine;

public class AudioPlayHelper : MonoBehaviour
{
    public KeyCode keycode = KeyCode.P;
    public AudioSource audioSource;
    public AudioSource audioSourceDeath;

    public void Update()
    {
        if (Input.GetKeyDown(keycode))
        {
            Play();
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            Play();
        }
    }

    public void Play()
    {
        if (audioSource != null)
        {
            audioSource.Play();
        }
    }

    public void PlayDeath()
    {
        if (audioSourceDeath != null)
        {
            audioSourceDeath.Play();
        }
    }
}