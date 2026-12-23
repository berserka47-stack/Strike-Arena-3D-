using UnityEngine;

namespace StrikeArena.Bootstrap
{
    /// <summary>
    /// Runtime defaults for the Android-first landscape prototype.
    /// Final quality and frame pacing must still be profiled on target devices.
    /// </summary>
    public sealed class MobileRuntimeSettings : MonoBehaviour
    {
        [SerializeField, Range(30, 120)] private int targetFps = 60;
        [SerializeField] private bool lockLandscape = true;

        private void Awake()
        {
            if (lockLandscape)
            {
                Screen.autorotateToPortrait = false;
                Screen.autorotateToPortraitUpsideDown = false;
                Screen.autorotateToLandscapeLeft = true;
                Screen.autorotateToLandscapeRight = true;
                Screen.orientation = ScreenOrientation.LandscapeLeft;
            }

            // Mobile platforms use targetFrameRate; vSyncCount is not the control here.
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = targetFps;
            Application.runInBackground = false;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
        }
    }
}