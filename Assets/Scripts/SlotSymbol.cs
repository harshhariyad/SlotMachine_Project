using UnityEngine;

[System.Serializable]
public class SlotSymbol
{
    public string symbolName;
    public Sprite sprite;
    public int payoutMultiplier = 2;
    public int spwanWeight = 10; // Higher number appears more oftenly.
}