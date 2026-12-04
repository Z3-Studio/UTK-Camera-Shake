using System;
using UnityEngine;
using Z3.Utils;

namespace Z3.CameraShake
{
    /// <summary>
    /// Receive the shake parameters and send them to the listeners
    /// </summary>
    public class Shaker : Singleton<Shaker>
    {
        public static event Action<ShakeResult> OnUpdateShake;
        public static bool ShakeActive { get; private set; } = true;

        private ShakeInstance currentShake;

        public static void SetActiveShake(bool enable)
        {
            ShakeActive = enable;

            if (!enable)
                UpdateShake(new ShakeResult());
        }
        
        public static ShakeInstance RequestShake(ShakeData shake) => Instance.OnShake(shake);

        private ShakeInstance OnShake(ShakeData shake)
        {
            ShakeInstance instance = new(shake);

            if (currentShake != null && currentShake.ShakeParameters.Priority > shake.Priority)
            {
                instance.StopImmediate(); // Note: Low priority shake is rejected, this method change the state to finished
                return instance;
            }

            currentShake?.StopImmediate();
            currentShake = instance;
            return instance;
        }

        private void Update()
        {
            if (currentShake == null)
                return;

            ShakeResult shake = currentShake.UpdateShake(Time.deltaTime);

            if (currentShake.IsFinished)
            {
                currentShake = null;
            }

            UpdateShake(shake);
        }

        public static void UpdateShake(ShakeResult shake) => OnUpdateShake?.Invoke(shake); // IMPORTANT: Used in gamepad rumble 
    }
}