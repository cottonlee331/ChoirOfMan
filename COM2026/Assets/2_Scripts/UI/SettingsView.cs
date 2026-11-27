using UnityEngine;

// 설정 패널: 볼륨 + 싱크 보정(캘리브레이션)
namespace ChoirOfMan
{
    public class SettingsView : MonoBehaviour
    {
        [Header("캘리브레이션")]
        [SerializeField] private int tapCount = 8;

        public double CalibratedOffsetMs { get; private set; }

        public void OnBgmVolumeChanged(float v)
        {
            // TODO: 프로필 저장 + 믹서 반영
        }

        public void OnSfxVolumeChanged(float v)
        {
            // TODO
        }

        /// <summary>메트로놈에 맞춰 tapCount번 탭 → 평균 오차를 LatencyOffsetMs로 저장</summary>
        public void BeginCalibration()
        {
            // TODO: 메트로놈 재생, 탭 시각 수집, 평균 오차 계산 후 FinishCalibration 호출
        }

        private void FinishCalibration(double offsetMs)
        {
            CalibratedOffsetMs = offsetMs;
            var gm = GameManager.Instance;
            if (gm == null) return;
            gm.Save.Profile.LatencyOffsetMs = offsetMs;
            gm.Save.Save();
        }
    }
}
