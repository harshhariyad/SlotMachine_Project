using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Reel : MonoBehaviour
{
    public Image[] slots; // Assign 5 images from top to bottom(index 2 is centre)
    //the fifth image is for symmetric middle + hidden buffers so there are no gaps while scrolling
    public float spacing = 105f;
    public float spinSpeed = 1200f;

    [HideInInspector]
    public bool isSpinning;

    public void Setup(Sprite[] allSprites)
    {
        for(int i = 0; i< slots.Length; i++)
        {
            slots[i].sprite = allSprites[i % allSprites.Length];//initially setting all slots to same image at allSprites[0]
        }
        UpdatePosition(0f);
    }

    public void Spin(Sprite targetSprite, float duration, Sprite[] allSprites)
    {
        StartCoroutine(SpinRoutine(targetSprite, duration, allSprites));
    }

    IEnumerator SpinRoutine(Sprite targetSprite, float duration, Sprite[] allSprites)
    {
        isSpinning = true;
        float timer = 0f;
        float offset = 0f;

        //Spin Fast for Given Duration
        while(timer < duration)
        {
            timer += Time.deltaTime;
            offset += spinSpeed * Time.deltaTime;

            while(offset >= spacing)
            {
                offset -= spacing;
                ShiftDown(allSprites[Random.Range(0, allSprites.Length)]);
            }

            UpdatePosition(offset);
            yield return null;
        }

        //Finish the current symbol step cleanly
        while(offset < spacing)
        {
            offset += spinSpeed * Time.deltaTime;
            UpdatePosition(Mathf.Min(offset, spacing));
            yield return null;
        }

        ShiftDown(targetSprite);
        for(int step = 0; step < 2; step++)
        {
            offset = 0;
            float currentSpeed = (step == 1) ? spinSpeed * 0.4f : spinSpeed;

            while(offset < spacing)
            {
                offset += currentSpeed * Time.deltaTime;
                UpdatePosition(Mathf.Min(offset, spacing));
                yield return null;
            }
            ShiftDown(allSprites[Random.Range(0, allSprites.Length)]);
        }
        
        UpdatePosition(0f);
        isSpinning = false;
    }
    void ShiftDown(Sprite newTopSprite)
    {
        for(int i = slots.Length -1; i > 0; i--)
        {
            slots[i].sprite = slots[i -1].sprite;
        }
        slots[0].sprite = newTopSprite;
    }
    void UpdatePosition(float offset)
    {
        for(int i = 0; i < slots.Length; i++)
        {
            float yPos = (2 - i) * spacing - offset;
            slots[i].rectTransform.anchoredPosition = new Vector2(0f, yPos);
        }
        
    }
}
