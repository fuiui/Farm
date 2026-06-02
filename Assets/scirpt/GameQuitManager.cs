using UnityEngine;

public class GameQuitManager : MonoBehaviour
{
    public void ExitGame()
    {
        Debug.Log("退出游戏按钮被点击");

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}