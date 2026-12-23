using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.UI;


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

    int betIndex;
    bool isSpinning = false;
    bool freeSpin = false;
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
        payTablePopup.SetActive(false);
        refillPopup.SetActive(false);
        statusText.text = "Press Spin or pull the Lever!";
        UpdateUI();
    }

    public void Spin()
    {
        if(isSpinning) return;

        int currentBet = betAmounts[betIndex];
        if(!freeSpin && credits < currentBet)
        {
            if(credits < betAmounts[0])
                refillPopup.SetActive(true);
            else
                statusText.text = "Lower your bet to spin!";
            return;
        }
        StartCoroutine(SpinRoutine(currentBet));
    }

    IEnumerator SpinRoutine(int currentBet)
    {
        isSpinning = true;
        bool usingFreeSpin = freeSpin;
        freeSpin = false;

        if(!usingFreeSpin)
            credits -= currentBet;

        leverImage.sprite = leverDownSprite;
        statusText.text = usingFreeSpin? "FREE SPIN!" : "Spinning...";
        UpdateUI();

        // Pick RNG outcome first, then spin each reel to stop it;
        SlotSymbol[] results = new SlotSymbol[reels.Length];
        for(int i = 0; i < reels.Length; i++)
        {
            results[i] = PickRandomSymbol();
            reels[i].Spin(results[i].sprite, 1.0f + (i * 0.45f), allSprites);
        }
        
        for(int i = 0; i < reels.Length; i++)
        {
            while (reels[i].isSpinning)
            {
                yield return null;
            }
        }

        CheckWin(results, currentBet, usingFreeSpin);

        isSpinning = false;
        leverImage.sprite = leverUpSprite;
        UpdateUI();

        if(!freeSpin && credits < betAmounts[0])
            refillPopup.SetActive(true);


    }

    SlotSymbol PickRandomSymbol()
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

    void CheckWin(SlotSymbol[] results, int bet, bool usingFreeSpin)
    {
        if(results[0] == results[1] && results[1] == results[2])
        {
            int winAmount = bet * results[0].payoutMultiplier;
            credits += winAmount;
            statusText.text = "3x " + results[0].symbolName + "! " + winAmount;
            winAnimator.SetTrigger("Win");
            return;
        }
        //Bounus: 2 Cherries return bet, 2 Sevens give 1 free spin
        int cherries = 0;
        int sevens = 0;
        for (int i = 0; i < results.Length; i++)
        {
            if (results[i].symbolName == "Cherry") cherries++;
            if (results[i].symbolName == "7") sevens++;
        }

        if(cherries == 2)
        {
            credits += bet;
            statusText.text = "2x Cherry Bonus! +" + bet;
            if (winAnimator != null) winAnimator.SetTrigger("Win");
        }
        else if (sevens == 2 && !usingFreeSpin)
        {
            freeSpin = true;
            statusText.text = "2x 7 Bonus! Free Spin!";
        }
        else
        {
            statusText.text = "Try again!";
        }
    }

    public void IncreaseBet()
    {
        if(isSpinning || betIndex>= betAmounts.Length - 1) return;
        betIndex++;
        UpdateUI();
    }
    public void DecreaseBet()
    {
        if(isSpinning || betIndex<= 0) return;
        betIndex--;
        UpdateUI();
    }

    public void RefillCredits()
    {
        credits = 1000;
        refillPopup.SetActive(false);
        statusText.text = "Credits Refilled";
        UpdateUI();
    }
    public void CloseRefillPopup() { refillPopup.SetActive(false); }
    public void OpenPaytable() { payTablePopup.SetActive(true); }
    public void ClosePaytable() { payTablePopup.SetActive(false); }

    void UpdateUI()
    {
        creditsText.text = "Credits: " + credits;
        betText.text = "Bet: " + betAmounts[betIndex];

        spinButton.interactable = !isSpinning;
        leverButton.interactable = !isSpinning;
        betMinusButton.interactable = !isSpinning && betIndex > 0;
        betPlusButton.interactable = !isSpinning && betIndex < betAmounts.Length - 1;
    }
}
