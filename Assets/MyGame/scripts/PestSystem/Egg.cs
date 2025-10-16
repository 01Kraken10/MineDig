using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class Egg : MonoBehaviour
{
    public int CurrentPetIndex;
    public float[] Chanses;
    public float EggPrice;
    public GameObject[] PetsUIPrefabs;
    public Transform PetUIParent;
    public Sprite[] PetSprites;
    public RectTransform EggImg, PetShyImg;
    public Image PetImg;
    public float AnimSpeed;
    Tween ShyLoop, PetLoop;
    public NoMoneyAnim noMoneyAnim;
    public Image[] PetsSilhouette;
    bool IsOpened;
    public PetManager petManager;
    public GameObject OpenBlock;
    public void OpenEgg()
    {
        if (MoneyManager.MoneyCounter >= EggPrice)
        {
            if (!IsOpened)
            {
                IsOpened = true;
                OpenBlock.SetActive(true);
                MoneyManager.MoneyCounter -= EggPrice;
                CurrentPetIndex = GetRandomPet();

                PetImg.sprite = PetSprites[CurrentPetIndex];
                Sequence animation = DOTween.Sequence();
                animation
                    .Append(EggImg.DORotate(new Vector3(0, 0, 15f), AnimSpeed/2))
                    .Append(EggImg.DORotate(new Vector3(0, 0, -15f), AnimSpeed/2))
                    .Append(EggImg.DORotate(new Vector3(0, 0, 15f), AnimSpeed/2))
                    .Append(EggImg.DORotate(new Vector3(0, 0, -15f), AnimSpeed/2))
                    .Append(EggImg.DORotate(new Vector3(0, 0, 0), AnimSpeed))
                    .Append(EggImg.DOScale(new Vector3(1.5f, 1.5f, 1.5f), AnimSpeed))
                    .Append(EggImg.DOScale(new Vector3(1f, 1f, 1f), AnimSpeed));

                animation.OnComplete(() =>
                {
                    ShyLoop = PetShyImg.DOScale(new Vector3(10, 10, 10), AnimSpeed * 2f).From(new Vector3(7, 7, 7)).SetLoops(-1, LoopType.Yoyo);
                    PetLoop = PetImg.transform.DOScale(new Vector3(1f, 1f, 1), AnimSpeed * 2f).From(new Vector3(0.75f, 0.75f, 0.75f)).SetLoops(-1, LoopType.Yoyo);
                    PetImg.gameObject.SetActive(true);
                    PetImg.DOFade(1, AnimSpeed);
                    PetsSilhouette[CurrentPetIndex].DOColor(new Color(1, 1, 1, 1), AnimSpeed * 2f);
                });
                Instantiate(PetsUIPrefabs[CurrentPetIndex], PetUIParent);
                petManager.PetsUI.Add(PetsUIPrefabs[CurrentPetIndex]);
                petManager.SavePets();
            }
        }
        else
        {
            noMoneyAnim.SendMessage();
        }
    }
    public void Close()
    {
        ShyLoop.Kill();
        PetLoop.Kill();
        OpenBlock.SetActive(false);
        PetShyImg.DOScale(Vector3.zero, AnimSpeed);
        PetImg.DOFade(0, AnimSpeed);
        PetImg.transform.DOScale(Vector3.zero, AnimSpeed)
        .OnComplete(() => 
        {
            PetImg.gameObject.SetActive(false);
            IsOpened = false;
        });
    }

    public int GetRandomPet()
    {
        float total = 0f;
        for (int i = 0; i < Chanses.Length; i++)
        {
            total += Chanses[i];
        }
        float RandomIndex = Random.Range(0f, total);

        float Counter = 0f;
        for (int i = 0; i < Chanses.Length; i++)
        {
            Counter += Chanses[i];
            if (RandomIndex <= Counter)
            {
                return i;
            }
        }
        return 0;
    }
}
