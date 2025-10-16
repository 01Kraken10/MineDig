using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class InventoryManager : MonoBehaviour
{
    public int MaxSlots, FilledSlots;
    public static bool CanMine = true;
    public string[] OreNames;
    public int[] OresCount;
    public float[] OrePrices;
    public Text[] OresCountText, OrePricesText;
    public Text TotalText, InventoryText;
    float[] Sum;
    public PetManager petManager;
    public float TotalMultiply;
    int TotalOres;
    private void Start()
    {
        LoadOres();
        Sum = new float[OreNames.Length];
        LoadOres();
        for (int i = 0; i < OresCount.Length; i++)
        {
            TotalOres += OresCount[i];
        }
        FilledSlots = TotalOres;
    }

    float TotalSum;

    private void Update()
    {
        for (int i = 0; i < OreNames.Length; i++)
        {
            OresCountText[i].text = OresCount[i].ToString();
            Sum[i] = OresCount[i] * OrePrices[i];
        }

        TotalSum = Sum.Sum();
        TotalMultiply = MultiplyArray();
        TotalText.text = (TotalSum * TotalMultiply).ToString("F0") + "$";

        CanMine = FilledSlots < MaxSlots;
        InventoryText.text = FilledSlots + "/" + MaxSlots;
        TotalOres = FilledSlots;
    }

    public float MultiplyArray()
    {
        float result = 1f;
        foreach (float force in petManager.PetsForce)
        {
            result *= force;
        }
        return result;
    }

    public void SellAll()
    {
        for (int i = 0; i < OreNames.Length; i++)
        {
            MoneyManager.MoneyCounter += (OresCount[i] * OrePrices[i]) * TotalMultiply;
            OresCount[i] = 0;
            PlayerPrefs.SetInt("Ore_" + i, 0);
        }
        PlayerPrefs.SetFloat("Money", MoneyManager.MoneyCounter);
        FilledSlots = 0;
    }

    private void LoadOres()
    {
        for (int i = 0; i < OresCount.Length; i++)
        {
            OresCount[i] = PlayerPrefs.GetInt("Ore_" + i);
        }
    }

    public void SaveOres()
    {
        for (int i = 0; i < OresCount.Length; i++)
        {
            PlayerPrefs.SetInt("Ore_" + i, OresCount[i]);
            Debug.Log(OreNames[i] + OresCount[i]);
        }
    }

    private void OnApplicationQuit()
    {
        SaveOres();
    }
    // private void OnApplicationPause()
    // {
    //     SaveOres();
    // }
}
