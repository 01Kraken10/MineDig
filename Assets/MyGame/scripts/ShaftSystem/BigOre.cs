using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BigOre : MonoBehaviour
{
    public Text HpText;
    public OreBlock oreBlock;
    public GameObject BuyPlane;
    public float OrePrice;
    public NoMoneyAnim noMoneyAnim;
    void Update()
    {
        HpText.text = oreBlock.CurrentHP.ToString();
        if (oreBlock.gameObject.activeInHierarchy == false)
        {
            BuyPlane.SetActive(true);
        }
    }
    public void BuyOre()
    {
        if (oreBlock.gameObject.activeInHierarchy == false)
        {
            if (MoneyManager.MoneyCounter >= OrePrice)
            {
                BuyPlane.SetActive(false);
                oreBlock.gameObject.SetActive(true);
                MoneyManager.MoneyCounter -= OrePrice;
                PlayerPrefs.SetFloat("Money", MoneyManager.MoneyCounter);
            }
            else
            {
                noMoneyAnim.SendMessage();
            }
        }
    }
}
