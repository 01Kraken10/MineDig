using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PetManager : MonoBehaviour
{
    public List<float> PetsForce;
    public List<GameObject> PetsGameobjects;
    public List<GameObject> PetsUI;
    public int MaxPets, CurrentPets;
    public InventoryManager inventoryManager;
    public Text InventoryText;
    public GameObject[] PetObjects;
    public GameObject[] PetsUIPrefabs;
    public Transform PetUIParent;
    public Transform Player;
    public float MinSpawnRange, MaxSpawnRange;

    private void Start()
    {
        LoadPets();
        InventoryText.text = CurrentPets.ToString() + "/" + MaxPets.ToString();
    }

    public void SummonPet(int PetIndex)
    {
        if (CurrentPets < MaxPets)
        {
            GameObject SummonedPet = Instantiate(PetObjects[PetIndex], Player.position, Quaternion.identity);
            SummonedPet.GetComponentInChildren<PetObject>().Player = Camera.main.gameObject.transform;
            SummonedPet.GetComponent<Following>().target = this.Player;
            SummonedPet.GetComponent<Rotater>().target = this.Player;
            PetsGameobjects.Add(SummonedPet);
            CurrentPets++;
        }
    }

    public void ChangeState(GameObject CalledPet)
    {
        PetUI CurrentPet = CalledPet.GetComponent<PetUI>();

        if (CurrentPet.IsEquiped == false)
        {
            // Снимаем питомца
            if (CurrentPets > 0)
            {
                PetsForce.Remove(CurrentPet.PetForce);
                for (int i = 0; i < PetsGameobjects.Count; i++)
                {
                    PetObject petObj = PetsGameobjects[i].GetComponentInChildren<PetObject>();
                    if (petObj != null && petObj.PetIndex == CurrentPet.PetIndex)
                    {
                        Destroy(PetsGameobjects[i]);
                        PetsGameobjects.RemoveAt(i);
                        break;
                    }
                }
                CurrentPets--;
            }
        }
        else
        {
            // Одеваем питомца
            if (CurrentPets < MaxPets)
            {
                PetsForce.Add(CurrentPet.PetForce);
                SummonPet(CurrentPet.PetIndex);
            }
            else
            {
                CurrentPet.ChoosedUI.SetActive(false);
                CurrentPet.IsEquiped = false;
            }
        }

        inventoryManager.MultiplyArray();
        InventoryText.text = CurrentPets.ToString() + "/" + MaxPets.ToString();
    }

    public void SavePets()
    {
        List<int> savedIndices = new List<int>();
        foreach (GameObject petUI in PetsUI)
        {
            if (petUI.TryGetComponent(out PetUI ui))
                savedIndices.Add(ui.PetIndex);
        }
        string save = string.Join(",", savedIndices);
        PlayerPrefs.SetString("SavedPets", save);
    }

    private void LoadPets()
    {
        if (!PlayerPrefs.HasKey("SavedPets")) return;

        string[] savedIndices = PlayerPrefs.GetString("SavedPets").Split(',');

        foreach (string indexStr in savedIndices)
        {
            if (int.TryParse(indexStr, out int index) && index >= 0 && index < PetsUIPrefabs.Length)
            {
                GameObject ui = Instantiate(PetsUIPrefabs[index], PetUIParent);
                PetsUI.Add(ui);
            }
        }
    }
}
