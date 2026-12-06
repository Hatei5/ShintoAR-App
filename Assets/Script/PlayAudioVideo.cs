using UnityEngine;
using UnityEngine.Video;

public class PlayAudioVideo : MonoBehaviour
{
    public VideoPlayer videoPlayer; // Inspectorで割り当て
    public AudioSource audioSource; // Inspectorで割り当て

    private bool isPlaying = false; // 再生中かどうかを管理

    public void TogglePlayPause()
    {
        if (videoPlayer != null && audioSource != null) // nullチェック
        {
            if (isPlaying)
            {
                // 再生中なら一時停止
                videoPlayer.Pause();
                audioSource.Pause();
                isPlaying = false;
            }
            else
            {
                // 停止中なら再生
                videoPlayer.Play();
                audioSource.Play();
                isPlaying = true;
            }
        }
        else
        {
            Debug.LogError("VideoPlayer または AudioSource が割り当てられていません！");
        }
    }
}
