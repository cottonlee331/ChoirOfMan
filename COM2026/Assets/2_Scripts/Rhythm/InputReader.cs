using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace ChoirOfMan
{
    /// <summary>
    /// 키보드(F/Space/J)와 화면 3버튼 입력을 BeatAction + 입력 DSP 시각으로 변환.
    /// </summary>
    public class InputReader : MonoBehaviour
    {
        private InputAction _left;
        private InputAction _right;
        private InputAction _clash;

        public event Action<BeatAction, double> OnAction;

        private void Awake()
        {
            _left = new InputAction("LeftCup", InputActionType.Button, "<Keyboard>/f");
            _clash = new InputAction("Clash", InputActionType.Button, "<Keyboard>/space");
            _right = new InputAction("RightCup", InputActionType.Button, "<Keyboard>/j");

            _left.performed += _ => Emit(BeatAction.LeftCup);
            _clash.performed += _ => Emit(BeatAction.Clash);
            _right.performed += _ => Emit(BeatAction.RightCup);
        }

        private void OnEnable()
        {
            _left?.Enable();
            _clash?.Enable();
            _right?.Enable();
        }

        private void OnDisable()
        {
            _left?.Disable();
            _clash?.Disable();
            _right?.Disable();
        }

        private void OnDestroy()
        {
            _left?.Dispose();
            _clash?.Dispose();
            _right?.Dispose();
        }

        /// <summary>모바일 화면 버튼(PointerDown)에서 호출. 0=왼컵, 1=부딪힘, 2=오른컵</summary>
        public void PressFromUI(int button)
        {
            switch (button)
            {
                case 0: Emit(BeatAction.LeftCup); break;
                case 1: Emit(BeatAction.Clash); break;
                case 2: Emit(BeatAction.RightCup); break;
            }
        }

        private void Emit(BeatAction action)
        {
            // TODO: InputSystem 이벤트 타임스탬프 → DSP 시각 변환으로 정밀도 개선
            OnAction?.Invoke(action, AudioSettings.dspTime);
        }
    }
}
