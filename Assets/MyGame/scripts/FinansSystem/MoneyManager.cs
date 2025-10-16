using UnityEngine;
using UnityEngine.UI;

public class MoneyManager : MonoBehaviour
{
    public static float MoneyCounter;
    public float IntermediaryMoneyCounter;
    public float ChangeMoneySpeed;
    public Text MoneyText;
    void Awake()
    {
        MoneyCounter = PlayerPrefs.GetFloat("Money");
    }
    private void Update() {
        IntermediaryMoneyCounter = Mathf.Lerp(IntermediaryMoneyCounter, MoneyCounter, ChangeMoneySpeed);
        MoneyText.text = Mathf.RoundToInt(IntermediaryMoneyCounter).ToString() + "$";
    }
    private void OnApplicationQuit() {
        PlayerPrefs.SetFloat("Money", MoneyCounter);
    }
    // private void OnApplicationPause() {
    //     PlayerPrefs.SetFloat("Money", MoneyCounter);
    // }
}
