using UnityEngine;

// (P3) 꾸미기 데이터
namespace ChoirOfMan
{
    public enum CostumeSlot
    {
        Hat,
        Top,
        Accessory
    }

    /// <summary>(P3) 꾸미기 아이템</summary>
    [CreateAssetMenu(fileName = "CostumeData", menuName = "ChoirOfMan/Costume Data")]
    public class CostumeData : ScriptableObject
    {
        public string Id;
        public CostumeSlot Slot;
        public Sprite Sprite;
    }
}
