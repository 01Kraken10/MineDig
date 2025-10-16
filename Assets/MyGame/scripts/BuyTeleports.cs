using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BuyTeleports : MonoBehaviour
{
    public GameObject[] ClosingPanels;
    public float[] TeleportsPrices;
    public NoMoneyAnim noMoneyAnim;

    private void Start()
    {
        LoadTeleports();
    }

    public void Buy(int TeleportIndex)
    {
        if (MoneyManager.MoneyCounter >= TeleportsPrices[TeleportIndex])
        {
            ClosingPanels[TeleportIndex].SetActive(false);
            MoneyManager.MoneyCounter -= TeleportsPrices[TeleportIndex];
            PlayerPrefs.SetInt("Teleport_" + TeleportIndex, 1); // сохраняем, что куплено
        }
        else
        {
            noMoneyAnim.SendMessage();
        }
    }

    private void LoadTeleports()
    {
        for (int i = 0; i < ClosingPanels.Length; i++)
        {
            if (PlayerPrefs.GetInt("Teleport_" + i, 0) == 1)
            {
                ClosingPanels[i].SetActive(false);
            }
        }
    }
}
