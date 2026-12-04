using UnityEngine;

public enum CostumeSlot { Hat, Top, Accessory }

/// (P3) 꾸미기 아이템
[CreateAssetMenu(fileName = "CostumeData", menuName = "ChoirOfMan/Costume Data")]
public class CostumeData : ScriptableObject
{
    public string Id;
    public CostumeSlot Slot;
    public Sprite Sprite;
}