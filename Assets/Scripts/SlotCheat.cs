using UnityEngine;
using System.Collections;

public class ReelCheat : MonoBehaviour
{
    public int symbolsCount = 9;
    public int reelIndex;
    public float snapSpeed = 5f;
    public bool cheatMode = true;
    public SlotMachine slotMachine;
    public GameObject reel;

    private bool isDragging = false;
    private Vector3 lastMousePos;
    private float anglePerSymbol;

    void Start()
    {
        anglePerSymbol = 360f / symbolsCount;
    }

    void OnMouseDown()
    {
        if (!cheatMode) return;
        isDragging = true;
        lastMousePos = Input.mousePosition;
    }

    void OnMouseDrag()
    {
        if (!isDragging || !cheatMode) return;

        Vector3 delta = Input.mousePosition - lastMousePos;
        float rotationAmount = delta.y * 0.5f; // чувствительность
        reel.transform.Rotate(-Vector3.forward, rotationAmount);

        lastMousePos = Input.mousePosition;
    }

    void OnMouseUp()
    {
        if (!cheatMode) return;
        isDragging = false;

        float currentAngle = reel.transform.localEulerAngles.z;
        currentAngle = (currentAngle + 360f) % 360f; // нормализуем (0..360)

        int nearestSymbol = Mathf.RoundToInt(currentAngle / anglePerSymbol) % symbolsCount;
        float targetAngle = nearestSymbol * anglePerSymbol;

        StopAllCoroutines();
        StartCoroutine(SnapToSymbol(targetAngle, nearestSymbol));
    }

    private IEnumerator SnapToSymbol(float targetAngle, int symbolIndex)
    {
        Quaternion startRot = reel.transform.localRotation;
        Quaternion endRot = Quaternion.Euler(0, 0, targetAngle);
        float t = 0f;

        while (t < 1f)
        {
            t += Time.deltaTime * snapSpeed;
            reel.transform.localRotation = Quaternion.Slerp(startRot, endRot, t);
            yield return null;
        }

        slotMachine.SetReelResult(reelIndex, symbolIndex);
        Debug.Log("Читер выбрал символ: " + symbolIndex);
    }
}