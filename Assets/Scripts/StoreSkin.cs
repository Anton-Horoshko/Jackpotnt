using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StoreSkin : MonoBehaviour
{
    public GlobalMoney globalMoney;
    public Button buyButton;
    public Button equipButton;
    public TMP_Text priceText;

    [Header("Skin")]
    public int skinId;
    public int skinPrice = 1000;

    [Header("Sound")]
    public AudioClip buySound;

    void Start()
    {
        if (IsSkinBought(skinId))
        {
            buyButton.gameObject.SetActive(false);
            equipButton.gameObject.SetActive(true);
        }
        else
        {
            buyButton.gameObject.SetActive(true);
            equipButton.gameObject.SetActive(false);
            priceText.text = skinPrice.ToString();
        }
    }

    public void BuySkin(int skinId)
    {
        if (globalMoney.Spend(skinPrice))
        {
            PlayerPrefs.SetInt("Skin_" + skinId, 1);
            buyButton.gameObject.SetActive(false);
            equipButton.gameObject.SetActive(true);
            SoundFXManager.Instance.PlaySound(buySound, 1f);
        }
    }

    public bool IsSkinBought(int skinId)
    {
        return PlayerPrefs.GetInt("Skin_" + skinId, 0) == 1;
    }

}