using UnityEngine;
using UnityEngine.UI;

public class MuteToggle : MonoBehaviour
{
    private bool isMuted = false; // ミュート状態
    [SerializeField] private Sprite muteIcon;   // ミュート時のアイコン
    [SerializeField] private Sprite unmuteIcon; // 音声オン時のアイコン
    [SerializeField] private Image buttonImage; // ボタンのImageコンポーネント
    [SerializeField] private AudioSource audioSource; // 操作対象のAudioSource

    void Start()
    {
        // ボタンを初期状態に設定
        UpdateButtonIcon();
    }

    public void ToggleMute()
    {
        isMuted = !isMuted; // 状態を切り替え

        if (audioSource != null)
        {
            audioSource.mute = isMuted; // AudioSourceのミュート状態を変更
        }

        UpdateButtonIcon(); // ボタンのアイコンを更新
    }

    private void UpdateButtonIcon()
    {
        // 現在の状態に応じてアイコンを切り替える
        if (isMuted)
        {
            buttonImage.sprite = muteIcon;
        }
        else
        {
            buttonImage.sprite = unmuteIcon;
        }
    }
}
