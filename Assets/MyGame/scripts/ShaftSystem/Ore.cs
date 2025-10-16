using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ore : MonoBehaviour
{
    public List<GameObject> Blocks;
    public Material[] BlockVariants;
    public float[] SpawnChances, OreHp, OrePrices;
    public InventoryManager Computer;
    public ParticleSystem DigEffect;
    public int[] OreIndexes;
    public string OresTag;
    public NoMoneyAnim noMoneyAnim;
    private void Start() {
        Transform[] ChildBlocks = GetComponentsInChildren<Transform>();
        foreach(Transform child in ChildBlocks)
        {
            if (child.tag == OresTag)
            {
                Blocks.Add(child.gameObject);
            }
        }
        SetBlocks();
    }
    public void SetBlocks()
    {
        for (int i = 0; i < Blocks.Count; i++)
        {
            if (Blocks[i] != null)
            {
                Blocks[i].SetActive(true);
                int CurrentOre = GetRandomOre();
                Blocks[i].GetComponentInChildren<MeshRenderer>().material = BlockVariants[CurrentOre];
                OreBlock OreScript = Blocks[i].GetComponent<OreBlock>();
                OreScript.RespawnBlock();
                OreScript.MaxHp = OreHp[CurrentOre];
                OreScript.CurrentHP = OreHp[CurrentOre];
                OreScript.MyIndex = OreIndexes[CurrentOre];
                OreScript.inventoryManager = Computer;
                OreScript.DestroyEffect = DigEffect;
            }
        }
    }
    public int GetRandomOre()
    {
        float total = 0f;
        for (int i = 0; i < SpawnChances.Length; i++)
        {
            total += SpawnChances[i];
        }
        float RandomIndex = Random.Range(0f, total);

        float Counter = 0f;
        for (int i = 0; i < SpawnChances.Length; i++)
        {
            Counter += SpawnChances[i];
            if (RandomIndex <= Counter)
            {
                return i;
            }
        }
        return 0;
    }
    public void GenerateShaft(float ShaftPrice)
    {
        if(MoneyManager.MoneyCounter >= ShaftPrice)
        {
            SetBlocks();
            MoneyManager.MoneyCounter -= ShaftPrice;
            PlayerPrefs.SetFloat("Money", MoneyManager.MoneyCounter);
        }
        else
        {
            noMoneyAnim.SendMessage();
        }
    }
}
