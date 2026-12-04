using UnityEngine;

namespace Z3.CameraShake
{
    public enum EShakeMethod
    {
        None,
        Awake,
        OnEnable,
        Start,
        OnDisable,
        OnDestroy
    }

    public enum EShakeStopMode
    {
        /// <summary> Skip to the fade out of the ShakeData. </summary>
        WithFade,
        /// <summary> Cut the shake without fade. </summary>
        Immediate
    }

    /// <summary>
    /// Plays a shake and stops it with this object's lifetime
    /// </summary>
    public class ShakePlayer : MonoBehaviour
    {
        [Header("Shake Player")]
        [SerializeField] private ShakeData shakeData;
        [SerializeField] private EShakeMethod playMethod = EShakeMethod.OnEnable;
        [SerializeField] private EShakeMethod stopMethod = EShakeMethod.OnDisable;
        [SerializeField] private EShakeStopMode stopMode;

        public bool IsPlaying => instance != null && !instance.IsFinished;

        private ShakeInstance instance;

        private void Awake() => OnMethod(EShakeMethod.Awake);
        private void OnEnable() => OnMethod(EShakeMethod.OnEnable);
        private void Start() => OnMethod(EShakeMethod.Start);
        private void OnDisable() => OnMethod(EShakeMethod.OnDisable);
        private void OnDestroy() => OnMethod(EShakeMethod.OnDestroy);

        private void OnMethod(EShakeMethod method)
        {
            if (stopMethod == method)
            {
                Stop();
            }

            if (playMethod == method)
            {
                Play();
            }
        }

        public void Play() => instance = Shaker.RequestShake(shakeData);

        public void Stop()
        {
            if (instance == null)
                return;

            if (stopMode == EShakeStopMode.Immediate)
            {
                instance.StopImmediate();
            }
            else
            {
                instance.StopWithFade();
            }

            instance = null;
        }
    }
}
