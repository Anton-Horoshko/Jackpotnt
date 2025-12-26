using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScreenSkin : MonoBehaviour
{
    public Material[] skins;
    private Renderer rend;

    void Start()
    {
        rend = GetComponent<Renderer>();
        //int screenSkinId = SkinManager.Instance.currentScreenSkinId;
        ApplyScreenSkin();
    }

    public void ApplyScreenSkin()
    {
        rend.material = skins[SkinManager.Instance.currentScreenSkinId];
    }
    public void SetScreenSkin(int skinId)
    {
        SkinManager.Instance.SetScreenSkinId(skinId);
        ApplyScreenSkin();
    }
}