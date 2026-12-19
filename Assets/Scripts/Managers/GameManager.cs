

using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    private static GameManager instance;
    public static GameManager Instance => instance;

    [Header("Audio Mixer")]
    [SerializeField] private AudioMixer audioMixer;

    [Header("Audio Sources")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource soundEffectSource;

    [Header("Music")]
    [SerializeField] private AudioClip mainMenuMusic;
    [SerializeField] private AudioClip gameMusic;

    [Header("Sound Effects")]
    [SerializeField] private AudioClip scoreSound;
    [SerializeField] private AudioClip playerDeathSound;

    private const string MasterVolumeParameter = "MasterVolume";
    private const string MusicVolumeParameter = "MusicVolume";
    private const string SFXVolumeParameter = "SFXVolume";

    private const float MinimumVolume = 0.0001f;
    private const float DefaultVolume = 1f;

    public void StopMusic()
    {
        if (musicSource != null)
        {
            musicSource.Stop();
            musicSource.clip = null;
        }
    }

    private void PlayMusic(AudioClip clip)
    {
        StopMusic();

        if (musicSource == null)
        {
            Debug.LogWarning("Music Source is not assigned!");
            return;
        }

        if (clip == null)
        {
            Debug.LogWarning("Music clip is not assigned!");
            return;
        }

        musicSource.clip = clip;
        musicSource.loop = true;
        musicSource.Play();

        Debug.Log($"Now playing: {clip.name}");
    }
    public void PlayMainMenuMusic()
    {
        PlayMusic(mainMenuMusic);
    }

    public void PlayGameMusic()
    {
        PlayMusic(gameMusic);
    }

    private void PlaySoundEffect(AudioClip clip)
    {
        if (soundEffectSource == null || clip == null)
        {
            return;
        }

        soundEffectSource.PlayOneShot(clip);
    }

    public void SetMasterVolume(float volume)
    {
        SetVolume(MasterVolumeParameter, volume);
    }

    public void SetMusicVolume(float volume)
    {
        SetVolume(MusicVolumeParameter, volume);
    }

    public void SetSFXVolume(float volume)
    {
        SetVolume(SFXVolumeParameter, volume);
    }

    private void SetVolume(string parameter, float volume)
    {
        if (audioMixer == null)
        {
            Debug.LogWarning("Audio Mixer is not assigned!");
            return;
        }

        volume = Mathf.Clamp01(volume);

        float decibels = Mathf.Log10(
            Mathf.Max(volume, MinimumVolume)) * 20f;

        if (!audioMixer.SetFloat(parameter, decibels))
        {
            Debug.LogWarning($"Audio Mixer parameter not found: {parameter}");
            return;
        }

        PlayerPrefs.SetFloat(parameter, volume);
    }

    public float GetMasterVolume()
    {
        return PlayerPrefs.GetFloat(
            MasterVolumeParameter, DefaultVolume);
    }

    public float GetMusicVolume()
    {
        return PlayerPrefs.GetFloat(
            MusicVolumeParameter, DefaultVolume);
    }

    public float GetSFXVolume()
    {
        return PlayerPrefs.GetFloat(
            SFXVolumeParameter, DefaultVolume);
    }

    private void LoadVolumeSettings()
    {
        SetMasterVolume(GetMasterVolume());
        SetMusicVolume(GetMusicVolume());
        SetSFXVolume(GetSFXVolume());
    }
}