using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class RederingZone : MonoBehaviour
{
    public float UpdateTime, RenderingRadius;
    public LayerMask BlocksLayer;
    public GameObject[] Blocks;
    float timer;
    public Ore[] Shafts;
    public int CurrentShaft;
    private void Start() {
        SetShaft(0);
    }
    public void SetShaft(int ShaftIndex)
    {
        CurrentShaft = ShaftIndex;
        // Получаем все объекты с тегом "ore"
        GameObject[] allBlocks = Shafts[ShaftIndex].Blocks.ToArray();
        Debug.Log(Shafts[ShaftIndex].Blocks.ToArray());
        List<GameObject> filteredBlocks = new List<GameObject>();

        foreach (GameObject block in allBlocks)
        {
            OreBlock oreBlock = block.GetComponent<OreBlock>();
            if (oreBlock != null && !oreBlock.AlwaysActive)
            {
                filteredBlocks.Add(block);
            }
        }
        for (int i = 0; i < Shafts.Length; i++)     //это поебень отключает все руды в шахтах, в которых нет игрока на данный момнет
        {
            if (i != ShaftIndex)
            {
                for (int a = 0; a < Shafts[i].Blocks.Count; a++)
                {
                    if (Shafts[i].Blocks[a].GetComponent<OreBlock>().AlwaysActive == false)
                    {
                        Shafts[i].Blocks[a].SetActive(false);
                    }
                    else
                    {
                        if(!Shafts[i].Blocks[a].GetComponent<OreBlock>().isDestroyed)
                        {
                            Shafts[i].Blocks[a].SetActive(true);
                        }
                        else
                        {
                            Shafts[i].Blocks[a].SetActive(false);
                        }
                    }
                }
            }
        }

        Blocks = filteredBlocks.ToArray();
    }

    private void Update() {
        if (Time.time > timer)
        {
            CheckAround();
            timer = Time.time + UpdateTime;
        }
    }

    public void CheckAround()
    {
        for (int i = 0; i < Blocks.Length; i++)
        {
            if (Blocks[i].GetComponent<OreBlock>().CurrentHP > 0)
            {
                Blocks[i].SetActive(true);
            }
            if (Vector3.Distance(Blocks[i].transform.position, transform.position) > RenderingRadius)
            {
                Blocks[i].SetActive(false);
            }
        }
    }
}
