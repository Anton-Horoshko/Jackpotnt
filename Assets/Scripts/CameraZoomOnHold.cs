using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Collections;

public class CameraZoomAndRotateUIButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public Camera cam;
    public InfoCanvasManager infoCanvasManager;

    [Header("Canvas Fade")]
    public CanvasGroup character;
    public CanvasGroup UI;
    public Image hand;

    [Header("Fade Speeds")]
    public float characterFadeSpeed = 10f;
    public float uiFadeSpeed = 5f;
    public float handFadeSpeed = 10f;

    [Header("Zoom Settings")]
    public float zoomOutSize = 6f;
    public float zoomInSize = 4f;
    public float zoomSpeed = 5f;

    [Header("Rotation Settings")]
    public Vector3 rotateOffset = new Vector3(5f, 15f, 0f);
    public float rotateSpeed = 3f;

    private Quaternion defaultRotation;

    private Coroutine zoomRoutine;
    private Coroutine rotationRoutine;
    private Coroutine characterFadeRoutine;
    private Coroutine uiFadeRoutine;
    private Coroutine handFadeRoutine;

    private Coroutine refreshInfoRoutine;

    private void Start()
    {
        if (cam == null)
            cam = Camera.main;

        defaultRotation = cam.transform.localRotation;
    }

    // ==================== EVENTS ====================

    public void OnPointerDown(PointerEventData eventData)
    {
        // Zoom out
        StartZoom(true);

        // Character visible
        StartFadeCanvas(character, 1f, characterFadeSpeed);

        // UI hidden
        StartFadeCanvas(UI, 0f, uiFadeSpeed);
        StartFadeImage(hand, 0f, handFadeSpeed);

        // Rotate
        StartRotation(true);

        if (refreshInfoRoutine != null)
            StopCoroutine(refreshInfoRoutine);

        refreshInfoRoutine = StartCoroutine(RefreshInfoWhilePressed());
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        // Zoom in
        StartZoom(false);

        // Character hidden
        StartFadeCanvas(character, 0f, characterFadeSpeed);

        // UI visible
        StartFadeCanvas(UI, 1f, uiFadeSpeed);
        StartFadeImage(hand, 1f, handFadeSpeed);

        // Reset rotation
        StartRotation(false);

        if (refreshInfoRoutine != null)
        {
            StopCoroutine(refreshInfoRoutine);
            refreshInfoRoutine = null;
        }
    }

    IEnumerator RefreshInfoWhilePressed()
    {
        while (true)
        {
            infoCanvasManager.RefreshInfo();
            yield return new WaitForSeconds(0.5f); // если не нужно так часто
        }
    }

    // ==================== ZOOM ====================

    void StartZoom(bool zoomOut)
    {
        if (zoomRoutine != null) StopCoroutine(zoomRoutine);
        zoomRoutine = StartCoroutine(ZoomRoutine(zoomOut));
    }

    IEnumerator ZoomRoutine(bool zoomOut)
    {
        float target = zoomOut ? zoomOutSize : zoomInSize;

        while (!Mathf.Approximately(cam.orthographicSize, target))
        {
            cam.orthographicSize = Mathf.MoveTowards(
                cam.orthographicSize,
                target,
                Time.deltaTime * zoomSpeed
            );

            yield return null;
        }
    }

    // ==================== ROTATION ====================

    void StartRotation(bool rotate)
    {
        if (rotationRoutine != null) StopCoroutine(rotationRoutine);
        rotationRoutine = StartCoroutine(RotationRoutine(rotate));
    }

    IEnumerator RotationRoutine(bool rotate)
    {
        Quaternion target = rotate
            ? Quaternion.Euler(defaultRotation.eulerAngles + rotateOffset)
            : defaultRotation;

        while (Quaternion.Angle(cam.transform.localRotation, target) > 0.1f)
        {
            cam.transform.localRotation = Quaternion.Slerp(
                cam.transform.localRotation,
                target,
                Time.deltaTime * rotateSpeed
            );

            yield return null;
        }

        cam.transform.localRotation = target;
    }

    // ==================== FADE CANVAS ====================

    void StartFadeCanvas(CanvasGroup cg, float targetAlpha, float speed)
    {
        Coroutine routine = null;

        // выбираем правильный корутин
        if (cg == character) routine = characterFadeRoutine;
        else if (cg == UI) routine = uiFadeRoutine;

        if (routine != null)
            StopCoroutine(routine);

        routine = StartCoroutine(FadeCanvasRoutine(cg, targetAlpha, speed));

        if (cg == character) characterFadeRoutine = routine;
        else if (cg == UI) uiFadeRoutine = routine;
    }

    IEnumerator FadeCanvasRoutine(CanvasGroup cg, float target, float speed)
    {
        while (!Mathf.Approximately(cg.alpha, target))
        {
            cg.alpha = Mathf.MoveTowards(cg.alpha, target, Time.deltaTime * speed);
            yield return null;
        }
    }

    // ==================== FADE IMAGE ====================

    void StartFadeImage(Image img, float targetAlpha, float speed)
    {
        if (handFadeRoutine != null)
            StopCoroutine(handFadeRoutine);

        handFadeRoutine = StartCoroutine(FadeImageRoutine(img, targetAlpha, speed));
    }

    IEnumerator FadeImageRoutine(Image img, float target, float speed)
    {
        Color c = img.color;

        while (!Mathf.Approximately(c.a, target))
        {
            c.a = Mathf.MoveTowards(c.a, target, Time.deltaTime * speed);
            img.color = c;
            yield return null;
        }
    }
}