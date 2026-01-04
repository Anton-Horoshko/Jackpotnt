using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Rendering;

public class SoundMixerManager : MonoBehaviour
{
    [SerializeField] private AudioMixer audioMixer;

    void Start()
    {
        SetMusicVolume();
        SetSFXVolume();

        if (PlayerPrefs.GetInt("musicVolume", 0) == 0)
        {
            PlayerPrefs.SetInt("musicVolume", -10);
            audioMixer.SetFloat("musicVolume", -10);
        }
    }


    public void SetMasterVolume()
    {
        int masterVolume = PlayerPrefs.GetInt("masterVolume", 0);
        audioMixer.SetFloat("masterVolume", masterVolume);
    }

    public void SetMusicVolume()
    {
        int musicVolume = PlayerPrefs.GetInt("musicVolume", 0);
        audioMixer.SetFloat("musicVolume", musicVolume);
    }

    public void SetSFXVolume()
    {
        int sfxVolume = PlayerPrefs.GetInt("soundFXVolume", 0);
        audioMixer.SetFloat("soundFXVolume", sfxVolume);
    }

    public void SwitchMusicVolume()
    {
        if (PlayerPrefs.GetInt("musicVolume", 0) == -10)
        {
            PlayerPrefs.SetInt("musicVolume", -80);
            audioMixer.SetFloat("musicVolume", -80);
        }
        else
        {
            PlayerPrefs.SetInt("musicVolume", -10);
            audioMixer.SetFloat("musicVolume", -10);
        }
    }

    public void SwitchSFXVolume()
    {
        if (PlayerPrefs.GetInt("soundFXVolume", 0) == 0)
        {
            PlayerPrefs.SetInt("soundFXVolume", -80);
            audioMixer.SetFloat("soundFXVolume", -80);
        }
        else
        {
            PlayerPrefs.SetInt("soundFXVolume", 0);
            audioMixer.SetFloat("soundFXVolume", 0);
        }
    }

}