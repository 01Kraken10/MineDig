using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RemoveSaves : MonoBehaviour
{
    private void OnDisable() {
        PlayerPrefs.DeleteAll();
    }
}
