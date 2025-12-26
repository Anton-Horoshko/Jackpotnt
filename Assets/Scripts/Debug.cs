using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DebugManager : MonoBehaviour
{
    public GlobalMoney globalMoney;

    public void PrintDebugMessage(string message)
    {
        Debug.Log("Debug Message: " + message);
    }

    public void ResetSaves()
    {
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();
        Debug.Log("PlayerPrefs очищены");
    }

    public void GiveMoney()
    {
        globalMoney.Transfer(1000);
    }

}
