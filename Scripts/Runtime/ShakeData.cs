using Unity.Cinemachine;
using UnityEngine;
using Z3.UIBuilder.Core;
using static UnityEngine.ParticleSystem;

namespace Z3.CameraShake
{
    /// <summary>
    /// ScriptableObject to store ShakeParameters
    /// </summary>
    /// Note: CreateAssetMenu is created by Editor class
    public class ShakeData : ScriptableObject
    {
        [Title("Shake Parameters")]
        [field: SerializeField] public int Priority { get; private set; }
        
        [field: SerializeField, Min(0.01f), Space] public float Duration { get; private set; } = 1f;
        [field: SerializeField] public MinMaxCurve Intensity { get; private set; } = new(1f, AnimationCurve.EaseInOut(0f, 1f, 1f, 0f));

        [field: SerializeField, Space] public bool Loop { get; private set; }
        
        [field: Range(0, 10), EnableIf(nameof(Loop)), Tooltip("Only used by StopWithFade")]
        [field: SerializeField] public float FadeOut { get; private set; }
        
        [field: SerializeField, Hide] public NoiseSettings NoiseSettings { get; private set; }

        // TODO: Remove, unused and kept only to preserve serialized values
        [Title("Legacy")]
        [SerializeField] private float fadeIn;
        [SerializeField] private float duration;
        [SerializeField] private float fadeOut;

        public void InvokeShaker() => Shaker.RequestShake(this);
    }
}
