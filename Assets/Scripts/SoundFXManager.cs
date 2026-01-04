using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundFXManager : MonoBehaviour
{
    public static SoundFXManager Instance;

    [SerializeField] private AudioSource audioSourcePrefab;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void PlaySound(AudioClip clip, float volume)
    {
        AudioSource audioSource = Instantiate(audioSourcePrefab);
        audioSource.clip = clip;
        audioSource.volume = volume;
        audioSource.Play();
        float clipLength = clip.length;
        Destroy(audioSource.gameObject, clipLength);
    }

    public void PlayRandomSoundFXClip(AudioClip[] audioClips, float volume)
    {
        int randomClip = Random.Range(0, audioClips.Length);
        AudioSource audioSource = Instantiate(audioSourcePrefab);
        audioSource.clip = audioClips[randomClip];
        audioSource.volume = volume;
        audioSource.Play();
        float clipLength = audioClips[randomClip].length;
        Destroy(audioSource.gameObject, clipLength);
    }
}