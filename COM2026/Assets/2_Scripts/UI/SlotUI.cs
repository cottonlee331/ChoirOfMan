using System;
using UnityEngine;
using UnityEngine.UI;

public class SlotUI : MonoBehaviour
{   
    [Serializable]
    struct SlotInfo{
        public BeatAction action;
        public Sprite sprite;
    }

    [SerializeField] Image slotImg;
    [SerializeField] SlotInfo[] sprites;
    [SerializeField] Sprite transition;

    public BeatAction slotAction {get; private set;}

    public float width => gameObject.GetComponent<RectTransform>().rect.width;

    public void Init(){
        slotImg.sprite = transition;
    }
    public void Init(BeatAction action){
        slotAction = action;
        foreach (var s in sprites) if(s.action == action) slotImg.sprite = s.sprite;
    }
    
    public void SetResult(Judgement j){
        switch(j){
            case Judgement.Perfect:
                slotImg.color = Color.deepSkyBlue;
            break;
            case Judgement.Good:
                slotImg.color = Color.greenYellow;
            break;
            case Judgement.Miss:
                slotImg.color = Color.darkGray;
            break;
        }
        Color c = slotImg.color;
        c.a = 0.7f;
        slotImg.color = c;
    }
}
