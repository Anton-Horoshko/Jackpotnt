using UnityEngine;

public class SkinManager : MonoBehaviour
{
    public static SkinManager Instance;

    public int currentScreenSkinId;
    public int currentCoverSkinId;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            LoadScreenSkin();
            LoadCoverSkin();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void SetScreenSkinId(int skinId)
    {
        currentScreenSkinId = skinId;
        PlayerPrefs.SetInt("CurrentScreenSkin", skinId);
    }

    public void SetCoverSkinId(int skinId)
    {
        currentCoverSkinId = skinId;
        PlayerPrefs.SetInt("CurrentCoverSkin", skinId);
    }

    void LoadScreenSkin()
    {
        currentScreenSkinId = PlayerPrefs.GetInt("CurrentScreenSkin", 0);
    }

    void LoadCoverSkin()
    {
        currentCoverSkinId = PlayerPrefs.GetInt("CurrentCoverSkin", 0);
    }
}