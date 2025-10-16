using UnityEngine;
using UnityEngine.UI;
using YG;

public class LocalizationText : MonoBehaviour
{
    public string RussianText, EnglishText, TurkishText;
    public Font[] Fonts;
    public Text MyText;
    void Start()
    {
        MyText = gameObject.GetComponent<Text>();
    }
    void Update()
    {
        if (YandexGame.EnvironmentData.language == "ru")
        {
            MyText.text = RussianText;
            MyText.font = Fonts[0];
        }
        else if (YandexGame.EnvironmentData.language == "en")
        {
            MyText.text = EnglishText;
            MyText.font = Fonts[0];
        }
        else if (YandexGame.EnvironmentData.language == "tr")
        {
            MyText.text = TurkishText;
            MyText.font = Fonts[1];
        }
        else
        {
            MyText.text = EnglishText;
            MyText.font = Fonts[0];
        }
    }
}
