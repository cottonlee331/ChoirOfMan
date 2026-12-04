using UnityEngine;

public class PlayerCharacter : MonoBehaviour
{
    [SerializeField] private InputReader input;
    [SerializeField] private MetronomeAudio audioOut;
    [SerializeField] private Animator animator;
    //[SerializeField] private CharacterAppearance appearance;

    private void OnEnable()
    {
        if (input != null) input.OnAction += HandleAction;
    }

    private void OnDisable()
    {
        if (input != null) input.OnAction -= HandleAction;
    }

    private void HandleAction(BeatAction a, double dsp)
    {
        if (audioOut != null && a!=BeatAction.UpCup && a!=BeatAction.DownCup) audioOut.PlayActionSfxNow(a); // 판정과 무관하게 즉시
        PlayAction(a);
    }

    public void PlayAction(BeatAction a)
    {
        animator.SetTrigger(a.ToString());
    }

}
