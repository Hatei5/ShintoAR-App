using UnityEngine;
using UnityEngine.SceneManagement; // シーン管理に必要

public class SceneChanger : MonoBehaviour
{
    public void ChangeScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }
}
