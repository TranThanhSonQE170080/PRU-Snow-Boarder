using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    [Header("Background Music")]
    [SerializeField] AudioClip backgroundMusic;
    private AudioSource bgmSource;

    private void Awake()
    {
        // SINGLETON: Chỉ 1 AudioManager trong game
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        // TẠO AUDIOSOURCE TỰ ĐỘNG
        bgmSource = gameObject.AddComponent<AudioSource>();
        bgmSource.loop = true;
        bgmSource.volume = 0.25f;
        bgmSource.playOnAwake = false;
    }

    private void Start()
    {
        // PHÁT NHẠC NỀN NGAY KHI CÓ FILE
        if (backgroundMusic != null)
        {
            bgmSource.clip = backgroundMusic;
            bgmSource.Play();
        }
    }

    // Dừng nhạc (nếu cần)
    public void StopMusic()
    {
        bgmSource.Stop();
    }
}