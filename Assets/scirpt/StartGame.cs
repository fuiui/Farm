using UnityEngine;
using UnityEngine.SceneManagement;

public class StartGame : MonoBehaviour
{
    public void StartMeun()
    {
        // 播放按钮点击音效
        if (SoundManager.instance != null)
        {
            SoundManager.instance.PlaySelectSound(); // 使用已有的选中/打开音效
            // 或者如果你想要专门的开始音效，可以添加：SoundManager.instance.PlayStartSound();
        }

        // 延迟加载场景，确保音效能完整播放
        Invoke("LoadNextScene", 0.3f);
    }

    private void LoadNextScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
}
