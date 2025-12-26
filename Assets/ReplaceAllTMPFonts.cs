using TMPro;
using UnityEngine;

public class ReplaceAllTMPFonts : MonoBehaviour
{
    public TMP_FontAsset newFont;

    void Start()
    {
        var texts = FindObjectsOfType<TMP_Text>(true);
        foreach (var t in texts)
        {
            t.font = newFont;
        }

        Debug.Log($"Заменено TMP_Text: {texts.Length}");
    }
}