using Unity.Cinemachine;

namespace Z3.CameraShake
{
    /// <summary>
    /// A data structure for holding shake parameters
    /// </summary>
    public class ShakeResult
    {
        /// <summary> Usually between 0 ~ 1, the intensity curve multiplier can go above </summary>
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
