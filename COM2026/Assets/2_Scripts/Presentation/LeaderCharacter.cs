using UnityEngine;

namespace ChoirOfMan
{
    /// <summary>선창 NPC</summary>
    public class LeaderCharacter : MonoBehaviour
    {
        [SerializeField] private RoundSequencer sequencer;
        [SerializeField] private Animator animator;

        private void OnEnable()
        {
            if (sequencer != null) sequencer.OnCallNote += HandleCallNote;
        }

        private void OnDisable()
        {
            if (sequencer != null) sequencer.OnCallNote -= HandleCallNote;
        }

        private void HandleCallNote(BeatNote note) => PlayAction(note.Action);

        public void PlayAction(BeatAction a)
        {
            // TODO: animator.SetTrigger(a.ToString())
        }

        /// <summary>"따라해!" 신호 (응답 단계 시작)</summary>
        public void PlayCue()
        {
            // TODO
        }
    }
}
