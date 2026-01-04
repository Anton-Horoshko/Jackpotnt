using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GamblerMood : MonoBehaviour
{
    [Range(0f, 1f)]
    [SerializeField] 
    private float initialMood = 0.6f;
    public SwitchSceneManager switchScene;
    public float Mood { get; private set; }
    public Image faceImage;
    public List<Sprite> faceSprites;

    public bool isGameOver;
    public GameObject lostSprite;

    public event Action<float> OnMoodChanged;

    private void Awake()
    {
        Mood = Mathf.Clamp01(initialMood);
        OnMoodChanged?.Invoke(Mood);
    }

    public void SetMood(float value)
    {
        Mood = Mathf.Clamp01(value);
        OnMoodChanged?.Invoke(Mood);
        CheckMoodZero();
        SetFaceImageByMood();
    }
    public void ChangeMoodLevel(float amount)
    {
        if (isGameOver) return;

        Mood = Mathf.Clamp01(Mood + amount);
        OnMoodChanged?.Invoke(Mood);

        if (Mood <= 0f)
        {
            isGameOver = true;
            StartCoroutine(CheckMoodZero());
        }

        SetFaceImageByMood();
    }

    private IEnumerator CheckMoodZero()
    {
        lostSprite.SetActive(true);

        Debug.Log("проигрыш. јзарт пропал.");

        yield return new WaitForSeconds(2.5f);

        switchScene.GoToScene(0);
    }

    private void SetFaceImageByMood()
    {
        if (faceSprites == null || faceSprites.Count == 0)
            return;

        int index = Mathf.Clamp(Mathf.RoundToInt(Mood * (faceSprites.Count - 1)), 0, faceSprites.Count - 1);
        faceImage.sprite = faceSprites[index];
    }
}