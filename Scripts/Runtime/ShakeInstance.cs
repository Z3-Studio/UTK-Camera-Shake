using UnityEngine;

namespace Z3.CameraShake
{
    /// <summary>
    /// A container that contains data for a shake instance.
    /// Modifying this shake data will result in global changes.
    /// </summary>
    public class ShakeInstance
    {
        /// <summary>
        /// The original shake parameters.
        /// Note that modifying these parameters will overwrite the original values.
        /// </summary>
        public ShakeData ShakeParameters { get; }

        /// <summary>
        /// The current state of the shake.
        /// </summary>
        public ShakeState State { get; private set; }

        public bool IsFinished => State == ShakeState.Stopped;

        private readonly float lerpFactor = Random.value;
        private float time;
        private float fade = 1f;

        internal ShakeInstance(ShakeData parameters)
        {
            ShakeParameters = parameters;
            State = ShakeState.Sustained;
        }

        /// <summary>
        /// Updates the shake timers and returns the resulting shake values.
        /// </summary>
        /// <param name="deltaTime">The delta time value to use. Typically this will be Time.deltaTime.</param>
        /// <returns>A ShakeResult containing the parameters of the current shake.</returns>
        internal ShakeResult UpdateShake(float deltaTime)
        {
            if (deltaTime == 0)
                return new ShakeResult(ShakeParameters.NoiseSettings, 0f);

            time += deltaTime;

            if (State == ShakeState.FadingOut)
            {
                fade -= deltaTime / ShakeParameters.FadeOut;
                if (fade <= 0f)
                {
                    State = ShakeState.Stopped;
                }
            }

            if (!ShakeParameters.Loop && time >= ShakeParameters.Duration)
            {
                State = ShakeState.Stopped;                
            }

            if (IsFinished)
                return new ShakeResult(ShakeParameters.NoiseSettings, 0f);

            float normalizedTime = Mathf.Repeat(time, ShakeParameters.Duration) / ShakeParameters.Duration;
            float power = ShakeParameters.Intensity.Evaluate(normalizedTime, lerpFactor) * fade;
            return new ShakeResult(ShakeParameters.NoiseSettings, power);
        }

        public void StopWithFade()
        {
            if (State == ShakeState.Sustained)
            {
                State = ShakeState.FadingOut;
            }
        }

        public void StopImmediate() => State = ShakeState.Stopped;
    }
}
