
using UnityEngine;

public class ResultCanvasAudio : MonoBehaviour
{
    [Header("AM THANH THANG")]
    public AudioSource winAudioSource;

    [Header("AM THANH THUA")]
    public AudioSource loseAudioSource;

    private bool hasPlayed = false;

    public void PlayWinSound()
    {
        if (hasPlayed) return;

        hasPlayed = true;

        if (winAudioSource != null)
            winAudioSource.Play();
    }

    public void PlayLoseSound()
    {
        if (hasPlayed) return;

        hasPlayed = true;

        if (loseAudioSource != null)
            loseAudioSource.Play();
    }
}
