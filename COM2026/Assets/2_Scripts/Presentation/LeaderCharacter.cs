using UnityEngine;


/// 선창 NPC
public class LeaderCharacter : MonoBehaviour
{
    [SerializeField] private RoundSequencer sequencer;
    [SerializeField] private Animator animator;

    private void OnEnable()
    {
        if (sequencer != null) sequencer.CallNote += HandleCallNote;
    }

    private void OnDisable()
    {
        if (sequencer != null) sequencer.CallNote -= HandleCallNote;
    }

    private void HandleCallNote(BeatNote note) => PlayAction(note.Action);

    public void PlayAction(BeatAction a){
        if(a == BeatAction.UpCup) a = BeatAction.DownCup;
        else if(a == BeatAction.DownCup) a = BeatAction.UpCup;
        animator.SetTrigger(a.ToString());
    }
}