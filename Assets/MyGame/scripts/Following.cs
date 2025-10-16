using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Following : MonoBehaviour
{
    public Transform target;
    public float MoveSpeed, SpeedRandom;
    private void OnEnable() {
        MoveSpeed = Random.Range(MoveSpeed - SpeedRandom, MoveSpeed + SpeedRandom);
    }
    void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, target.position, Time.deltaTime * MoveSpeed);
    }
}
