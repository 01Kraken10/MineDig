using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using Unity.Mathematics;
using UnityEngine;

public class OreBlock : MonoBehaviour
{
    public float MaxHp;
    public float CurrentHP;
    public AnimationCurve curve;
    public Transform OreMesh;
    public int MyIndex;
    public InventoryManager inventoryManager;
    public bool isDestroyed;
    public ParticleSystem DestroyEffect;
    public bool AlwaysActive = false;
    public int OreCounter = 1; // кроче, это то сколько руд ты получишь при ломании этого блока
    private void OnEnable() {
        RespawnBlock();
    }
    public void RespawnBlock()
    {
        CurrentHP = MaxHp;
        isDestroyed = false;
        OreMesh.localScale = Vector3.one;
    }
    public void TakeDamage(float damage)
    {
        if (isDestroyed){
            //gameObject.SetActive(false);  
            return;
        }

        CurrentHP -= damage;

        float CurrentScale = CurrentHP / MaxHp;
        if (CurrentHP < 0)
        {
            CurrentScale = 0;
        }
        OreMesh.DOScale(new Vector3(CurrentScale, CurrentScale, CurrentScale), 0.25f)
            .SetEase(curve)
            .OnComplete(() =>
            {
                if (CurrentHP <= 0 && !isDestroyed)
                {
                    isDestroyed = true;
                    inventoryManager.OresCount[MyIndex] += OreCounter;
                    inventoryManager.FilledSlots += OreCounter;
                    inventoryManager.SaveOres();
                    ParticleSystem effect = Instantiate(DestroyEffect, transform.position, quaternion.identity);
                    effect.GetComponent<ParticleSystemRenderer>().material = gameObject.GetComponentInChildren<MeshRenderer>().material;
                    gameObject.SetActive(false);
                }
            });
    }
}
