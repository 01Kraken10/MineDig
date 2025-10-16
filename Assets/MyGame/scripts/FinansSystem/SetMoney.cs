using UnityEngine;

public class SetMoney : MonoBehaviour
{
    [SerializeField]public float Money;
    void Start()
    {
        MoneyManager.MoneyCounter = Money;
    }
}
