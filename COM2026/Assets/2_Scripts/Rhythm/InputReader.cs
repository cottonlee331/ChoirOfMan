using System;
using UnityEngine;
using UnityEngine.InputSystem;

/// 키보드(F/Space/J)와 화면 3버튼 입력을 BeatAction + 입력 DSP 시각으로 변환.
public class InputReader : MonoBehaviour
{
    private InputAction _left;
    private InputAction _right;
    private InputAction _up;
    private InputAction _down;
    private InputAction _clash;

    public event Action<BeatAction, double> OnAction;

    private void Awake(){
        _clash = new InputAction("Clash", InputActionType.Button, "<Keyboard>/space");
        _left = new InputAction("LeftCup", InputActionType.Button, "<Keyboard>/leftArrow");
        _right = new InputAction("RightCup", InputActionType.Button, "<Keyboard>/rightArrow");
        _up = new InputAction("UpCup", InputActionType.Button, "<Keyboard>/upArrow");
        _down = new InputAction("DownCup", InputActionType.Button, "<Keyboard>/downArrow");

        _clash.performed += _ => Emit(BeatAction.Clash);
        _left.performed += _ => Emit(BeatAction.LeftCup);
        _right.performed += _ => Emit(BeatAction.RightCup);
        _up.performed += _ => Emit(BeatAction.UpCup);
        _down.performed += _ => Emit(BeatAction.DownCup);
    }

    private void OnEnable()
    {
        _clash?.Enable();
        _left?.Enable();
        _right?.Enable();
        _up?.Enable();
        _down?.Enable();
    }

    private void OnDisable()
    {
        _clash?.Disable();
        _left?.Disable();
        _right?.Disable();
        _up?.Disable();
        _down?.Disable();
    }

    private void OnDestroy()
    {
        _clash?.Dispose();
        _left?.Dispose();
        _right?.Dispose();
        _up?.Dispose();
        _down?.Dispose();
    }

    /// 모바일 화면 버튼(PointerDown)에서 호출. 0=왼컵, 1=부딪힘, 2=오른컵
    public void PressFromUI(int button)
    {
        switch (button)
        {
            case 0: Emit(BeatAction.LeftCup); break;
            case 1: Emit(BeatAction.Clash); break;
            case 2: Emit(BeatAction.RightCup); break;
            case 3: Emit(BeatAction.UpCup); break;
            case 4: Emit(BeatAction.DownCup); break;
        }
    }

    private void Emit(BeatAction action)
    {
        // TODO: InputSystem 이벤트 타임스탬프 → DSP 시각 변환으로 정밀도 개선
        OnAction?.Invoke(action, AudioSettings.dspTime);
    }
}
