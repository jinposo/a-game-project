using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("BGM")]
    public AudioClip bgmMainMenu;
    public AudioClip bgmMap;
    public AudioClip bgmBattle;
    public AudioClip bgmBoss;

    [Header("音量")]
    [Range(0f, 1f)] public float bgmVolume = 0.6f;

    private AudioSource bgmSource;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        bgmSource = gameObject.AddComponent<AudioSource>();
        bgmSource.loop = true;
        bgmSource.playOnAwake = false;
        bgmSource.spatialBlend = 0f;
        bgmSource.volume = bgmVolume;
    }

    public void PlayBGM(AudioClip clip)
    {
        if (clip == null || bgmSource == null) return;

        // 同一首正在播放就不打断
        if (bgmSource.clip == clip && bgmSource.isPlaying) return;

        bgmSource.clip = clip;
        bgmSource.volume = bgmVolume;
        bgmSource.Play();
    }

    public void StopBGM()
    {
        if (bgmSource != null)
            bgmSource.Stop();
    }

    // ---------------- 静态快捷调用 ----------------

    public static void PlayMainMenuBGM()
    {
        if (Instance != null) Instance.PlayBGM(Instance.bgmMainMenu);
    }

    public static void PlayMapBGM()
    {
        if (Instance != null) Instance.PlayBGM(Instance.bgmMap);
    }

    public static void PlayBattleBGM(bool isBoss)
    {
        if (Instance == null) return;
        Instance.PlayBGM(isBoss ? Instance.bgmBoss : Instance.bgmBattle);
    }

    public static void StopBGMStatic()
    {
        if (Instance != null) Instance.StopBGM();
    }
}