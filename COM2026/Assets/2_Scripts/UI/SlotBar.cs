using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SlotBar : MonoBehaviour
{
    [SerializeField] HorizontalLayoutGroup slotBar;
    [SerializeField] SlotUI slotPrefab;

    private readonly List<SlotUI> _slots = new List<SlotUI>();
    private RectTransform rectTransform;
    private Conductor _conductor;
    private double distPerBeat;
    private float _startX;
    private bool _running = false;
    private int idx = 0;

    void Awake(){
        distPerBeat = (slotPrefab.width+slotBar.spacing)*2;
        rectTransform = gameObject.GetComponent<RectTransform>();
        _startX = rectTransform.anchoredPosition.x;
    }

    public void Init(BeatPattern p, Conductor c){
        _conductor = c;
        idx = 0;
        rectTransform.anchoredPosition = new Vector2(_startX, rectTransform.anchoredPosition.y);

        foreach(var s in _slots) Destroy(s.gameObject);
        _slots.Clear();
        for(int i = 0; i<4; i++){
            SlotUI slot = Instantiate(slotPrefab,transform);
            slot.name = $"Transition_{i}";
            slot.Init();
            _slots.Add(slot);
            slot = Instantiate(slotPrefab,transform);
            slot.name = $"Blank_{i}";
            slot.Init(BeatAction.Idle);
            _slots.Add(slot);
        }
        for(int j = 0; j<p.SlotCount; j++){
            SlotUI slot = Instantiate(slotPrefab,transform);
            slot.name = $"Pattern_{j}";
            slot.Init(p.Slots[j].Action);
            _slots.Add(slot);
        }
    }

    public void SetResult(Judgement j){
        if(idx>=8)Debug.Log($"Result{idx-8}");
        _slots[idx].SetResult(j);
        do idx++; while(idx<_slots.Count && _slots[idx].slotAction == BeatAction.Idle);
        if(idx >= _slots.Count) idx = _slots.Count-1;
    }
    public void Run()=> _running = true;
    public void Stop()=>_running = false;

    void Update(){
        if (!_running || _conductor == null) return;
        float x = _startX - (float)(_conductor.CurrentBeat * distPerBeat);
        rectTransform.anchoredPosition = new Vector2(x, rectTransform.anchoredPosition.y);
    }
}
