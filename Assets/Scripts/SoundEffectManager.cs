using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SoundEffectManager : MonoBehaviour
{
    public static SoundEffectManager Instance;

    private static AudioSource[] audioSources;

    [SerializeField] private AudioClip[] soundArray;
    [SerializeField] private Slider sfxSlider;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            audioSources = GetComponents<AudioSource>();

            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void Play(int soundIndex)
    {
        if (soundIndex >= 0 && soundIndex < soundArray.Length)
        {
            AudioClip audioClip = soundArray[soundIndex];
            if (soundIndex == 7 && !audioSources[1].isPlaying)
            {
                audioSources[1].PlayOneShot(audioClip);
            }
            else
            {
                audioSources[0].PlayOneShot(audioClip);
            }
        }
    }

    public static void SetVolume(float volume)
    {
        audioSources[0].volume = volume;
        audioSources[1].volume = volume;
    }

    public void OnValueChanged()
    {
        SetVolume(sfxSlider.value);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sfxSlider.onValueChanged.AddListener(delegate { OnValueChanged(); });
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
