using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.UI;
using Unity.VisualScripting;


public class SlotMachine : MonoBehaviour
{
    public SlotSymbol[] symbols;
    public Reel[] reels;

    [Header("Game Settings")]
    public int credits = 1000;
    public int[] betAmounts = { 10, 50, 100 };

    [Header("UI")]
    public TMP_Text creditsText;
    public TMP_Text betText;
    public TMP_Text statusText;
    public Button spinButton;
    public Button leverButton;
    public Button betMinusButton;
    public Button betPlusButton;
    public Image leverImage;
    public Sprite leverUpSprite;
    public Sprite leverDownSprite;
    public Animator winAnimator;

    [Header("Popups")]
    public GameObject payTablePopup;
    public GameObject refillPopup;


    bool isSpinning;
    Sprite[] allSprites;

    void Start()
    {
        allSprites = new Sprite[symbols.Length];
        for(int i = 0; i < symbols.Length; i++)
        {
            allSprites[i] = symbols[i].sprite;
        }
        
        for(int i = 0; i < reels.Length; i++)
        {
            reels[i].Setup(allSprites);
        }
        statusText.text = "Press Spin or pull the Lever!";
    }

    void Spin()
    {
        StartCoroutine(SpinRoutine());
    }

    IEnumerator SpinRoutine()
    {
        isSpinning = true;

        leverImage.sprite = leverDownSprite;
        statusText.text = "Spinning...";
        UpdateUI();

        SlotSymbol[] results = new SlotSymbol[reels.Length];
        for(int i = 0; i < reels.Length; i++)
        {
            results[i] = PickRandomSymbol();
            reels[i].Spin(results[i].sprite, 1 + (i * 0.45f), allSprites);
        }
        
        for(int i = 0; i < reels.Length; i++)
        {
            while (reels[i].isSpinning)
            {
                yield return null;
            }
        }
        CheckWin();

        isSpinning = false;


    }

    private SlotSymbol PickRandomSymbol()
    {
        int totalWeight = 0;
        for(int i = 0; i< symbols.Length; i++)
        {
            totalWeight += symbols[i].spwanWeight;
        }
        int roll = Random.Range(0, totalWeight);
        int sum = 0;
        
        for(int i = 0; i< symbols.Length; i++)
        {
            sum += symbols[i].spwanWeight;
            if(roll < sum)
                return symbols[i];
        }

        return symbols[0];
    }

    void CheckWin()
    {
        
    }
    void UpdateUI()
    {
        
    }
}
