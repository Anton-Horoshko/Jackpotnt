using System;
using TMPro;
using UnityEngine;

public class GlobalMoney : MonoBehaviour
{
    public static GlobalMoney Instance { get; private set; }
    public int TotalMoney { get; private set; } = 0;
    public int earning = 0;

    public event Action<int> OnMoneyChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        // Можно загрузить сохранённые деньги при старте
        TotalMoney = PlayerPrefs.GetInt("TotalMoney", 0);
    }

    public void Transfer(int amount)
    {
        earning = amount;
        TotalMoney += amount;
        OnMoneyChanged?.Invoke(TotalMoney);
        Save();
    }

    public bool Spend(int amount)
    {
        if (amount > TotalMoney) return false;
        TotalMoney -= amount;
        OnMoneyChanged?.Invoke(TotalMoney);
        Save();
        return true;
    }

    private void Save()
    {
        PlayerPrefs.SetInt("TotalMoney", TotalMoney);
        PlayerPrefs.Save();
    }
}