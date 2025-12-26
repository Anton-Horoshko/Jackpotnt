using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Wallet : MonoBehaviour
{
    public int Balance { get; private set; } = 0;
    public event Action<int> OnBalanceChanged;

    public void SetMoney(int amount)
    {
        Balance = amount;
        OnBalanceChanged?.Invoke(Balance);
        Debug.Log($"Баланс установлен: {Balance}");
    }

    public void Add(int amount)
    {
        Balance += amount;
        OnBalanceChanged?.Invoke(Balance);
        Debug.Log($"Добавлено {amount}. Баланс: {Balance}");
    }

    public bool Spend(int amount)
    {
        /*if (amount > Balance)
        {
            Debug.Log("Недостаточно средств");
            return false;
        }*/
        Balance -= amount;
        OnBalanceChanged?.Invoke(Balance);
        Debug.Log($"Списано {amount}. Баланс: {Balance}");
        return true;
    }
}