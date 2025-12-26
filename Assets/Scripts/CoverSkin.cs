using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class CoverSkin : MonoBehaviour
{
    public Sprite[] skins;
    private Image image;

    void Start()
    {
        image = GetComponent<Image>();
        ApplyCoverSkin();
    }

    public void ApplyCoverSkin()
    {
        image.sprite = skins[SkinManager.Instance.currentCoverSkinId];
    }
    public void SetCoverSkin(int skinId)
    {
        SkinManager.Instance.SetCoverSkinId(skinId);
        ApplyCoverSkin();
    }
}