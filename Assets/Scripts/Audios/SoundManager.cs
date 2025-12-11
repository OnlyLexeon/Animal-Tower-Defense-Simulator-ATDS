using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;

    [SerializeField] public AudioSource _musicSource, _effectsSource, _pithcedSource, _gameOver;
    [SerializeField] private AudioClip[] Music;

    public String clipName;

    private void Awake()
    {
        Instance = this;

        //for first timers, set these as default
        if (!PlayerPrefs.HasKey("MusicVolume")) PlayerPrefs.SetFloat("MusicVolume", 0.5f);
        else ChangeMusicVolume(PlayerPrefs.GetFloat("MusicVolume"));

        if (!PlayerPrefs.HasKey("SoundVolume")) PlayerPrefs.SetFloat("SoundVolume", 0.5f);
        else ChangeSoundVolume(PlayerPrefs.GetFloat("SoundVolume"));

        if (!PlayerPrefs.HasKey("GunsVolume")) PlayerPrefs.SetFloat("GunsVolume", 0.25f);
        else ChangeGunsVolume(PlayerPrefs.GetFloat("GunsVolume"));
    }

    //(also plays on start) if audio stop playing, play another
    private void Update()
    {
        if (!_musicSource.isPlaying && Time.timeScale != 0)
        {
            AudioClip clip = Music[UnityEngine.Random.Range(0, Music.Length)];
            SoundManager.Instance.PlayMusic(clip);

            clipName = clip.name;
        }
    }

    public void PlayMusic(AudioClip clip)
    {
        _musicSource.PlayOneShot(clip);
    }

    public void PlaySound(AudioClip clip)
    {
        _effectsSource.PlayOneShot(clip);
    }

    public void PlaySoundPitched(AudioClip clip)
    {
        _pithcedSource.pitch = UnityEngine.Random.Range(1.25f, 2.25f);
        _pithcedSource.PlayOneShot(clip);
    }

    public void ChangeMusicVolume(float value)
    {
        _musicSource.volume = value;
    }

    public void ChangeSoundVolume(float value)
    {
        _effectsSource.volume = value;
    }

    public void ChangeGunsVolume(float value)
    {
        _pithcedSource.volume = value;
    }    

    public void ToggleEffects()
    {
        _effectsSource.mute = !_effectsSource.mute;
        _pithcedSource.mute = !_pithcedSource.mute;
    }

    public void ToggleMusic()
    {
        _musicSource.mute = !_musicSource.mute;
    }

    public void SkipSong()
    {
        _musicSource.Stop();
        _gameOver.Stop();
    }

    public void GameOverSong(AudioClip clip)
    {
        _musicSource.Stop();
        
        _gameOver.volume = _musicSource.volume;
        if (_gameOver.volume <= 0.25f)
        {
            _gameOver.volume = _musicSource.volume + 0.25f;
        }

        if (!_gameOver.isPlaying) _gameOver.PlayOneShot(clip);
    }

    public void BossSong(AudioClip clip)
    {
        _musicSource.Stop();
        _musicSource.PlayOneShot(clip);
    }

    public void PauseMusic()
    {
        _musicSource.Pause();
    }
    public void UnPauseMusic()
    {
        _musicSource.UnPause();
    }
}
