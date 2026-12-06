using System.Collections;
using TMPro;
using UnityEngine;

public class TextReveal : MonoBehaviour
{
    public TMP_Text textComponent;  // TextMeshProコンポーネント
    public float revealSpeed = 0.05f;  // 各文字の表示間隔

    private void Start()
    {
        // 初期化とアニメーション開始
        textComponent.maxVisibleCharacters = 0;
        StartCoroutine(RevealText());
    }

    private IEnumerator RevealText()
    {
        int totalCharacters = textComponent.text.Length;  // 全文字数を取得

        for (int i = 0; i <= totalCharacters; i++)
        {
            textComponent.maxVisibleCharacters = i;  // 表示する文字数を更新
            yield return new WaitForSeconds(revealSpeed);  // 次の文字まで待機
        }
    }
}

