namespace Z3.CameraShake
{
    /// <summary>
    /// Represents the current state of a shake.
    /// </summary>
    public enum ShakeState
    {
        /// <summary>
        /// The shake is starting / fading in.
        /// </summary>
        FadingIn, // TODO: Unused since ShakeData has an intensity curve, remove with the legacy fields

        /// <summary>
        /// The shake is playing its intensity curve.
        /// </summary>
        Sustained,

        /// <summary>
        /// The shake is stopping / fading out.
        /// </summary>
        FadingOut,

        /// <summary>
        /// The shake has fully stopped.
        /// </summary>
        Stopped
    }
}
