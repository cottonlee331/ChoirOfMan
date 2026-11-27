using System;
using System.Collections.Generic;
using UnityEngine;

namespace ChoirOfMan
{
    /// <summary>꾸미기 연결 지점. 지금은 기본 의상만.</summary>
    public class CharacterAppearance : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer hatRenderer;
        [SerializeField] private SpriteRenderer topRenderer;
        [SerializeField] private SpriteRenderer accessoryRenderer;
        [SerializeField] private List<CostumeData> catalog = new List<CostumeData>();

        public void Apply(PlayerProfile p)
        {
            // TODO: p.EquippedCostumes의 Id로 catalog에서 찾아 슬롯별 스프라이트 교체
        }
    }
}
