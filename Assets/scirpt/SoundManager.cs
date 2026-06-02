using UnityEngine;
using UnityEngine.SceneManagement;

public class SoundManager : MonoBehaviour
{
    public static SoundManager instance;

    public AudioSource sfxSource;
    public AudioSource bgmSource; // 背景音乐源

    public AudioClip farmingSound;//锄地
    public AudioClip buySound;//购买
    public AudioClip sellSound;//出售音效
    public AudioClip closeSound; // 关闭音效
    public AudioClip selectSound; //选中/打开音效
    public AudioClip harvestSound; // 收获音效
    public AudioClip startGameSound; // 开始游戏音效

    public AudioClip mainBGM;

    [Header("各场景BGM")]
    public AudioClip startSceneBGM;
    public AudioClip sampleSceneBGM;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    public static void Initialize()
    {
        // 如果实例已经存在，直接返回
        if (instance != null) return;

        // 加载预制件
        GameObject soundManagerPrefab = Resources.Load<GameObject>("Prefabs/SoundManager");

        if (soundManagerPrefab != null)
        {
            // 实例化预制件
            GameObject soundManagerObject = Instantiate(soundManagerPrefab);
            soundManagerObject.name = "SoundManager";
            DontDestroyOnLoad(soundManagerObject);
        }
        else
        {
            Debug.LogError("SoundManager 预制件未找到！请确保路径为 Resources/Prefabs/SoundManager");
        }
    }

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            // 只在构建版本中使用DontDestroyOnLoad，编辑器模式下不用
            if (!Application.isEditor)
            {
                DontDestroyOnLoad(gameObject);
            }
            InitializeBGM();

            SceneManager.sceneLoaded += OnSceneLoaded;

        }
        else
        {
            Destroy(gameObject);
        }
    }

    void OnDestroy()
    {
        // 移除监听防止内存泄漏
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Debug.Log($"场景已加载: {scene.name}");
        UpdateBGMForScene(scene.name);
    }

    void UpdateBGMForScene(string sceneName)
    {
        AudioClip targetBGM = null;

        // 根据场景名称选择对应的BGM
        switch (sceneName)
        {
            case "Start Scene":
            case "Start Scenes":
                targetBGM = startSceneBGM;
                break;
            case "SampleScene":
                targetBGM = sampleSceneBGM;
                break;
            // 添加更多场景...
            default:
                targetBGM = mainBGM; // 默认使用mainBGM
                break;
        }

        // 切换BGM
        if (targetBGM != null && bgmSource != null)
        {
            // 如果已经在播放相同的BGM，就不重复播放
            if (bgmSource.clip == targetBGM && bgmSource.isPlaying)
                return;

            bgmSource.clip = targetBGM;
            bgmSource.Play();
            Debug.Log($"切换到场景 {sceneName} 的BGM: {targetBGM.name}");
        }
        else
        {
            Debug.LogWarning($"场景 {sceneName} 没有设置BGM");
        }
    }


    void Start()
    {
        PlayBGM();
    }

    void InitializeBGM()
    {
        // 确保有BGM AudioSource
        if (bgmSource == null)
        {
            bgmSource = gameObject.AddComponent<AudioSource>();
        }

        // 设置BGM参数
        bgmSource.loop = true;
        bgmSource.volume = 0.5f; // BGM音量通常比音效低
        bgmSource.playOnAwake = false;
    }

    // 播放背景音乐
    public void PlayBGM(AudioClip customBGM = null)
    {
        AudioClip bgmToPlay = customBGM != null ? customBGM : mainBGM;
        
        if (bgmSource != null && bgmToPlay != null)
        {
            bgmSource.clip = bgmToPlay;
            bgmSource.Play();
        }
    }


    // 停止背景音乐
    public void StopBGM()
    {
        if (bgmSource != null)
        {
            bgmSource.Stop();
        }
    }

    // 设置BGM音量
    public void SetBGMVolume(float volume)
    {
        if (bgmSource != null)
        {
            bgmSource.volume = Mathf.Clamp01(volume);
        }
    }

    // 设置音效音量
    public void SetSFXVolume(float volume)
    {
        if (sfxSource != null)
        {
            sfxSource.volume = Mathf.Clamp01(volume);
        }
    }


    public void PlayFarmingSound()
    {
        //添加调试信息
        Debug.Log($"尝试播放 farmingSound - sfxSource: {sfxSource != null}, farmingSound: {farmingSound != null}");

        if (sfxSource != null && farmingSound != null)
        {
            sfxSource.PlayOneShot(farmingSound);
            Debug.Log("farmingSound 播放成功");
        }
        else
        {
            Debug.LogError($"无法播放音效 - sfxSource: {sfxSource != null}, farmingSound: {farmingSound != null}");
        }
    }

    public void PlayBuySound()
    {
        if (sfxSource != null && buySound != null)
        {
            sfxSource.PlayOneShot(buySound);
        }
    }


public void PlaySellSound()
    {
        if (sfxSource != null && sellSound != null)
        {
            sfxSource.PlayOneShot(sellSound);
        }
    }

    // 播放关闭音效
    public void PlayCloseSound()
    {
        if (sfxSource != null && closeSound != null)
        {
            sfxSource.PlayOneShot(closeSound);
        }
    }

    // 播放选中/打开音效
    public void PlaySelectSound()
    {
        if (sfxSource != null && selectSound != null)
        {
            sfxSource.PlayOneShot(selectSound);
        }
    }

    // 播放收获音效
    public void PlayHarvestSound()
    {
        if (sfxSource != null && harvestSound != null)
        {
            sfxSource.PlayOneShot(harvestSound);
        }
    }

    //播放开始游戏音效
    public void PlayStartGameSound()
    {
        if (sfxSource != null && startGameSound != null)
        {
            sfxSource.PlayOneShot(startGameSound);
        }
    }
}



