using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class CharacterUI : MonoBehaviour
{
    [Header("UI References")]
    public RectTransform introPanel;
    public Image shadowImage;

    [Header("Timing")]
    public float slideDuration = 0.6f;
    public float visibleDuration = 2f;
    public Vector2 offscreenPosition = new Vector2(1200f, 0f);
    public Vector2 onScreenPosition = new Vector2(0f, 0f);
    public Vector3 shadowStartPoint = new Vector2(-1118f, -546f);
    public Vector3 shadowEndPoint = new Vector2(1300f, -546f);

    public AudioClip enterClip;

    private bool isPlaying = false;

    public void ShowIntro()
    {
        if (isPlaying) return;
        SoundFXManager.Instance.PlaySound(enterClip, 1.0f);
        StartCoroutine(ShowRoutine());
    }

    private IEnumerator ShowRoutine()
    {
        isPlaying = true;

        // включаем объект
        gameObject.SetActive(true);
        introPanel.anchoredPosition = offscreenPosition;

        // анимация выезда
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / slideDuration;
            introPanel.anchoredPosition = Vector2.Lerp(offscreenPosition, onScreenPosition, Mathf.SmoothStep(0, 1, t));
            yield return null;
        }

        // небольшая пауза для просмотра
        yield return new WaitForSeconds(visibleDuration);

        // анимация уезда обратно
        t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / slideDuration;
            introPanel.anchoredPosition = Vector2.Lerp(onScreenPosition, offscreenPosition, Mathf.SmoothStep(0, 1, t));
            yield return null;
        }

        gameObject.SetActive(false);
        isPlaying = false;
    }
}