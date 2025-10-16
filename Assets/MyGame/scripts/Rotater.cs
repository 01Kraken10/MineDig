using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Rotater : MonoBehaviour
{
    public Transform target;
    public float RotateSpeed, SpeedRandom;
    float RandomRotate;
    Vector3 TargetEuler;
    Quaternion OffsetRotation;
    public float PetRange;
    public Transform Pet;
    private void OnEnable() {
        RotateSpeed = Random.Range(RotateSpeed - SpeedRandom, RotateSpeed + SpeedRandom);
        PetRange = Random.Range(1f, 2f);
        Pet.localPosition = new Vector3(0, 0, PetRange);
        RandomRotate = Random.Range(-90f, 270f);
    }
    void Update()
    {
        TargetEuler = target.transform.rotation.eulerAngles;
        TargetEuler.y += RandomRotate;
        OffsetRotation = Quaternion.Euler(TargetEuler);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, OffsetRotation, Time.deltaTime * RotateSpeed);
    }
}
