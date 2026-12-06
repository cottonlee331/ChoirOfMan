using System.Collections;
using UnityEngine;
using TMPro;

public class TextGlowPulse : MonoBehaviour
{
    [SerializeField] private TMP_Text text;
        [SerializeField] private float peakPower = 0.6f;
        [SerializeField] private float holdTime = 0.2f;   // 글로우 유지
        [SerializeField] private float fadeTime = 0.3f;   // 사라지는 시간

        private Material _mat;
        private Coroutine _running;

        private void Awake()
        {
            _mat = text.fontMaterial; // 인스턴스 생성 → 이 텍스트만 바뀜
            _mat.SetFloat(ShaderUtilities.ID_GlowPower, 0f);
        }

        public void Play()
        {
            if (_running != null) StopCoroutine(_running);
            _running = StartCoroutine(Pulse());
        }

        private IEnumerator Pulse()
        {
            _mat.SetFloat(ShaderUtilities.ID_GlowPower, peakPower);
            yield return new WaitForSeconds(holdTime);

            float t = 0f;
            while (t < fadeTime)
            {
                t += Time.deltaTime;
                float p = Mathf.Lerp(peakPower, 0f, t / fadeTime);
                _mat.SetFloat(ShaderUtilities.ID_GlowPower, p);
                yield return null;
            }
            _mat.SetFloat(ShaderUtilities.ID_GlowPower, 0f);
            _running = null;
        }
}
