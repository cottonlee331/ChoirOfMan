using TMPro;
using UnityEngine;

public class RankSlotPrefab : MonoBehaviour
{
    [SerializeField] TMP_Text rankText;
    [SerializeField] TMP_Text nameText;
    [SerializeField] TMP_Text scoreText;
    
    public void Init(int rank, string name, int score){
        rankText.text = $"{rank} 위";
        nameText.text = name;
        scoreText.text = $"{score} 점";
    }
}
