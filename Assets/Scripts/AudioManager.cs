using UnityEngine;
using System;

public class AudioManager : MonoBehaviour
{
    private static AudioManager instance;
    
    public bool disableHeroSpawnSound = false; // 1
    public static AudioManager Instance
    {
        get
        {
            if (instance == null)
            {
                GameObject prefab = Resources.Load<GameObject>("AudioManager");
                if(prefab != null)
                {
                    GameObject obj = Instantiate(prefab);
                    instance = obj.GetComponent<AudioManager>();
                    DontDestroyOnLoad(obj);
                }
            }
            return instance;
        }
    }

    [SerializeField] private AudioSource bgmAudioSource;
    [SerializeField] private AudioClip bgmClip;
    [SerializeField] private AudioSource sfxAudioSource;
    [SerializeField] private AudioClip[] sfxClips;
    [SerializeField] private AudioClip[] voiceClips;
    
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
        
        DontDestroyOnLoad(this);
    }

    void Start()
    {
        PlayBGM();
    }

    public void PlayBGM()
    {
        bgmAudioSource.clip = bgmClip;
        bgmAudioSource.loop = true;
        bgmAudioSource.Play();
    }

    public void PlaySFX(string clipName)
    {
        // Находим нужный аудиоклип по имени
        AudioClip clip = Array.Find(sfxClips, x => x.name == clipName);

        // Проверяем, найден ли клип
        if (clip == null)
        {
            Debug.LogWarning("Audio clip not found: " + clipName);
            return;
        }

        // Воспроизводим найденный клип
        sfxAudioSource.PlayOneShot(clip);
    }
    
    public void PlayVoice(string characterName)
    {
        if (disableHeroSpawnSound) return;

        AudioClip clip = Array.Find(voiceClips, x => x.name == characterName);

        if (clip == null)
        {
            Debug.LogWarning("Voice clip not found: " + characterName);
            return;
        }

        sfxAudioSource.PlayOneShot(clip);
    }
    
    void OnApplicationFocus(bool hasFocus)
    {
        AudioListener.pause = !hasFocus;
        
        if (hasFocus && !bgmAudioSource.isPlaying)
        {
            bgmAudioSource.Play();
        }
    }

    void OnApplicationPause(bool pauseStatus)
    {
        AudioListener.pause = pauseStatus;

        if (!pauseStatus && !bgmAudioSource.isPlaying)
        {
            bgmAudioSource.Play();
        }
    }
    
    public void MuteBGM(bool mute)
    {
        if (bgmAudioSource != null)
        {
            bgmAudioSource.mute = mute;
        }
    }
    
    public void MuteAll(bool mute)
    {
        if (bgmAudioSource != null)
            bgmAudioSource.mute = mute;
        if (sfxAudioSource != null)
            sfxAudioSource.mute = mute;
    }

}
