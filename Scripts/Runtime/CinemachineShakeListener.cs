using Unity.Cinemachine;
using UnityEngine;

namespace Z3.CameraShake
{
    /// <summary>
    /// Apply shake in the associeted virtual camera
    /// </summary>
    public class CinemachineShakeListener : MonoBehaviour
    {
        [Range(0f, 10f)]
        [SerializeField] private float effectMultiplier = 1f;
        [SerializeField] private CinemachineBasicMultiChannelPerlin basicMultiChannelPerlin;

        private void Reset()
        {
            if (!basicMultiChannelPerlin)
                TryGetComponent(out basicMultiChannelPerlin);
        }

        private void OnEnable()
        {
            basicMultiChannelPerlin.NoiseProfile = null;
            Shaker.OnUpdateShake += OnUpdateShake;
        }

        private void OnDisable()
        {
            Shaker.OnUpdateShake -= OnUpdateShake;
        }

        public void OnUpdateShake(ShakeResult result)
        {
            float power = result.Power * effectMultiplier * Shaker.GlobalIntensity;
            basicMultiChannelPerlin.NoiseProfile = result.NoiseSettings;
            basicMultiChannelPerlin.AmplitudeGain = power;
            basicMultiChannelPerlin.FrequencyGain = power;
        }
    }
}
