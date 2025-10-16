using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlaySound : MonoBehaviour
{
    public AudioSource Sound;
    public float MinPitch, MaxPitch;
    public void Play()
    {
        Sound.pitch = Random.Range(MinPitch, MaxPitch);
        Sound.Play();
    }
}
