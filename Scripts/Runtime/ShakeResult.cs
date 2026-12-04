using Unity.Cinemachine;

namespace Z3.CameraShake
{
    /// <summary>
    /// A data structure for holding shake parameters
    /// </summary>
    public class ShakeResult
    {
        /// <summary> Value between 0 ~ 1 </summary>
        public float Power { get; }
        public NoiseSettings NoiseSettings { get; }

        public ShakeResult() { }
        public ShakeResult(NoiseSettings noiseSettings, float power)
        {
            NoiseSettings = noiseSettings;
            Power = power;
        }
    }
}
