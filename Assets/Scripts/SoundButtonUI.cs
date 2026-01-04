using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class SoundButtonUI : MonoBehaviour
{
    public TMP_Text sfx;
    public TMP_Text music;

    void Start()
    {
        UpdateSFXText();
        UpdateMusicText();
    }

    public void UpdateSFXText()
    {
        if (PlayerPrefs.GetInt("soundFXVolume", 0) == -80)
            sfx.fontStyle = FontStyles.Strikethrough;
        else
            sfx.fontStyle = FontStyles.Normal;
    }
    public void UpdateMusicText()
    {
        if (PlayerPrefs.GetInt("musicVolume", 0) == -80)
            music.fontStyle = FontStyles.Strikethrough;
        else
            music.fontStyle = FontStyles.Normal;
    }
}