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
        animator.SetTrigger(a.ToString());
    }

    /// "따라해!" 신호 (응답 단계 시작)
    public void PlayCue()
    {
        // TODO
    }
}