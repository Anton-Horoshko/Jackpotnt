using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ButtonsSound : MonoBehaviour
{
    public AudioClip buttonClickSound;
    public AudioClip buyButtonSound;
    public AudioClip equipButtonSound;

    public void PlayButtonClickSound()
    {
        SoundFXManager.Instance.PlaySound(buttonClickSound, 1.0f);
    }
    public void PlayBuyButtonSound()
    {
        SoundFXManager.Instance.PlaySound(buyButtonSound, 1.0f);
    }
    public void PlayEquipButtonSound()
    {
        SoundFXManager.Instance.PlaySound(equipButtonSound, 1.0f);
    }
}
