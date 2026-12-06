using UnityEngine;

public class ScreenshotButton : MonoBehaviour
{
    public void CaptureScreenshot()
    {
        // ファイル名をユニークにする（日時付き）
        string fileName = $"Screenshot_{System.DateTime.Now:yyyy-MM-dd_HH-mm-ss}.png";
        string filePath = $"{Application.persistentDataPath}/{fileName}";

        // スクリーンショットを保存
        ScreenCapture.CaptureScreenshot(fileName);

        // 保存場所をデバッグログで確認
        Debug.Log($"Screenshot saved to: {filePath}");
    }
}

