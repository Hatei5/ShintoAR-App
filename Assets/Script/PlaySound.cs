using UnityEngine;

public class PlaySound : MonoBehaviour
{
    public AudioSource audioSource; // AudioSourceをここにアタッチ

    public void PlayButtonSound()
    {
        if (audioSource != null)
        {
            audioSource.Play(); // 音を再生
        }
    }
}
