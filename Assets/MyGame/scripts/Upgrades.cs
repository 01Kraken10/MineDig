using TMPro;
using UnityEngine;
using UnityEngine.UI;
using YG;

public class Upgrades : MonoBehaviour
{
    public float AnimationSpeed;
    public NoMoneyAnim noMoneyAnim;

    [Header("Pickaxe")]
    public float[] PickaxePrices;
    public int PickaxeIndex;
    public Text PickaxeText;
    public Pickaxe pickaxe;
    public float[] PickaxeForces;
    public Image[] PickaxeProgressBlocks;

    [Header("Inventory")]
    public float[] InventoryPrices;
    public int InventoryIndex;
    public Text InvenrotyText;
    public float[] InvenrotyUpgrades;
    public InventoryManager inventoryManager;
    public Image[] InventoryProgressBlocks;

    [Header("Teleport")]
    public float[] TeleportPrices;
    public int TeleportIndex;
    public Text TeleportText;
    public float[] TeleportUpgrades;
    public Image[] TeleportProgressBlocks;
    public TeleportCooldown teleportCooldown;

    [Header("PetInventory")]
    public float[] PetInventoryPrices;
    public int PetInventoryIndex;
    public Text PetInventoryText;
    public PetManager petManager;
    public int[] MaxPetInventory;
    public Image[] PetInventoryProgressBlocks;

    private void Start()
    {
        // Загрузка сохранений
        PickaxeIndex = PlayerPrefs.GetInt("PickaxeIndex", 0);
        InventoryIndex = PlayerPrefs.GetInt("InventoryIndex", 0);
        TeleportIndex = PlayerPrefs.GetInt("TeleportIndex", 0);
        //Debug.Log(TeleportIndex);
        PetInventoryIndex = PlayerPrefs.GetInt("PetInventoryIndex", 0);

        // Применение прокачек
        Debug.Log("Prepare");
        pickaxe.PickaxeForce = PickaxeForces[PickaxeIndex];
        inventoryManager.MaxSlots = Mathf.RoundToInt(InvenrotyUpgrades[InventoryIndex]);
        teleportCooldown.MainCooldown = TeleportUpgrades[TeleportIndex];
        petManager.MaxPets = MaxPetInventory[PetInventoryIndex];
        Debug.Log("Finish");

        // Отображение текста
        PickaxeText.text = PickaxeIndex == 9 ? GetLocalizedMax() : PickaxePrices[PickaxeIndex].ToString() + "$";
        InvenrotyText.text = InventoryIndex == 9 ? GetLocalizedMax() : InventoryPrices[InventoryIndex].ToString() + "$";
        TeleportText.text = TeleportIndex == 9 ? GetLocalizedMax() : TeleportPrices[TeleportIndex].ToString() + "$";
        if (TeleportIndex == 9)
        {
            Debug.Log("Max");
            Debug.Log(GetLocalizedMax());
        }
        PetInventoryText.text = PetInventoryIndex == 5 ? GetLocalizedMax() : PetInventoryPrices[PetInventoryIndex].ToString() + "$";
    }

    private void Update()
    {
        // Кирка
        if (PickaxeIndex >= 1)
        {
            PickaxeProgressBlocks[PickaxeIndex - 1].fillAmount = Mathf.Lerp(PickaxeProgressBlocks[PickaxeIndex - 1].fillAmount, 1, Time.deltaTime * AnimationSpeed);
            for (int i = 0; i < PickaxeIndex - 1; i++)
            {
                PickaxeProgressBlocks[i].fillAmount = 1;
            }
        }

        // Инвентарь
        if (InventoryIndex >= 1)
        {
            InventoryProgressBlocks[InventoryIndex - 1].fillAmount = Mathf.Lerp(InventoryProgressBlocks[InventoryIndex - 1].fillAmount, 1, Time.deltaTime * AnimationSpeed);
            for (int i = 0; i < InventoryIndex - 1; i++)
            {
                InventoryProgressBlocks[i].fillAmount = 1;
            }
        }

        // Телепорт
        if (TeleportIndex >= 1)
        {
            TeleportProgressBlocks[TeleportIndex - 1].fillAmount = Mathf.Lerp(TeleportProgressBlocks[TeleportIndex - 1].fillAmount, 1, Time.deltaTime * AnimationSpeed);
            for (int i = 0; i < TeleportIndex - 1; i++)
            {
                TeleportProgressBlocks[i].fillAmount = 1;
            }
        }

        // Инвентарь питомцев
        if (PetInventoryIndex >= 1)
        {
            PetInventoryProgressBlocks[PetInventoryIndex - 1].fillAmount = Mathf.Lerp(PetInventoryProgressBlocks[PetInventoryIndex - 1].fillAmount, 1, Time.deltaTime * AnimationSpeed);
            for (int i = 0; i < PetInventoryIndex - 1; i++)
            {
                PetInventoryProgressBlocks[i].fillAmount = 1;
            }
        }
    }


    public void UpgradePickaxe()
    {
        if (PickaxeIndex != 9)
        {
            if (PickaxePrices[PickaxeIndex] <= MoneyManager.MoneyCounter)
            {
                MoneyManager.MoneyCounter -= PickaxePrices[PickaxeIndex];
                PickaxeIndex += 1;
                pickaxe.PickaxeForce = PickaxeForces[PickaxeIndex];
                PickaxeText.text = PickaxeIndex == 9 ? GetLocalizedMax() : PickaxePrices[PickaxeIndex].ToString() + "$";
                PlayerPrefs.SetInt("PickaxeIndex", PickaxeIndex);
                PlayerPrefs.SetFloat("Money", MoneyManager.MoneyCounter);
            }
            else
            {
                noMoneyAnim.SendMessage();
            }
        }
    }

    public void UpgradeInventory()
    {
        if (InventoryIndex != 9)
        {
            if (InventoryPrices[InventoryIndex] <= MoneyManager.MoneyCounter)
            {
                MoneyManager.MoneyCounter -= InventoryPrices[InventoryIndex];
                InventoryIndex += 1;
                inventoryManager.MaxSlots = Mathf.RoundToInt(InvenrotyUpgrades[InventoryIndex]);
                InvenrotyText.text = InventoryIndex == 9 ? "макс" : InventoryPrices[InventoryIndex].ToString() + "$";
                PlayerPrefs.SetInt("InventoryIndex", InventoryIndex);
                PlayerPrefs.SetFloat("Money", MoneyManager.MoneyCounter);
            }
            else
            {
                noMoneyAnim.SendMessage();
            }
        }
    }

    public void UpgradeTeleport()
    {
        if (TeleportIndex != 9)
        {
            if (TeleportPrices[TeleportIndex] <= MoneyManager.MoneyCounter)
            {
                MoneyManager.MoneyCounter -= TeleportPrices[TeleportIndex];
                teleportCooldown.MainCooldown = TeleportUpgrades[TeleportIndex];
                TeleportIndex += 1;
                TeleportText.text = TeleportIndex == 9 ? "макс" : TeleportPrices[TeleportIndex].ToString() + "$";
                PlayerPrefs.SetInt("TeleportIndex", TeleportIndex);
                PlayerPrefs.SetFloat("Money", MoneyManager.MoneyCounter);
            }
            else
            {
                noMoneyAnim.SendMessage();
            }
        }
    }

    public void UpgradePetInventory()
    {
        if (PetInventoryIndex != 5)
        {
            if (PetInventoryPrices[PetInventoryIndex] <= MoneyManager.MoneyCounter)
            {
                MoneyManager.MoneyCounter -= PetInventoryPrices[PetInventoryIndex];
                PetInventoryIndex += 1;
                petManager.MaxPets = MaxPetInventory[PetInventoryIndex];
                PetInventoryText.text = PetInventoryIndex == 5 ? "макс" : PetInventoryPrices[PetInventoryIndex].ToString() + "$";
                PlayerPrefs.SetInt("PetInventoryIndex", PetInventoryIndex);
                PlayerPrefs.SetFloat("Money", MoneyManager.MoneyCounter);
            }
            else
            {
                noMoneyAnim.SendMessage();
            }
        }
    }

    private string GetLocalizedMax()
    {
        switch (YandexGame.EnvironmentData.language)
        {
            case "ru": return "макс.";
            case "en": return "max.";
            case "tr": return "maks.";
            default: return "max.";
        }
    }
}
