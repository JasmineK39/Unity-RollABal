using UnityEngine;

public class BacksoundManager : MonoBehaviour
{
    public static BacksoundManager Instance;  // biar bisa dipanggil dari mana aja
    public AudioSource musicSource;           // drag AudioSource ke sini

    void Awake()
    {
        // pastikan hanya ada satu instance
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // musik tetap jalan saat ganti scene
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void PlayMusic()
    {
        if (!musicSource.isPlaying)
            musicSource.Play();
    }

    public void StopMusic()
    {
        if (musicSource.isPlaying)
            musicSource.Stop();
    }

    public void PauseMusic()
    {
        if (musicSource.isPlaying)
            musicSource.Pause();
    }

    public void ResumeMusic()
    {
        if (!musicSource.isPlaying)
            musicSource.UnPause();
    }

    public void SetVolume(float volume)
    {
        musicSource.volume = volume;
    }

}

