using YG;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.UI;

public class TakePlayerLanguage : MonoBehaviour
{
    [DllImport("_Internal")]
    private static extern string GetLanguage();
    public string CurrentLanguage;
    public static TakePlayerLanguage playerLanguage;
    private void Awake() {
        if (playerLanguage == null)
        {
            playerLanguage = this;
            DontDestroyOnLoad(gameObject);
        }
        if (CurrentLanguage != null)
        {
            CurrentLanguage = GetLanguage();
        }
    }
}
