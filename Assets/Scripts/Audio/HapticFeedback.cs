using UnityEngine;

public static class HapticFeedback
{
    public static void Vibrate()
    {
        if (!Application.isMobilePlatform)
            return;

#if UNITY_ANDROID || UNITY_IOS

        if (SettingsManager.Instance == null)
            return;

        if (!SettingsManager.Instance.VibrationEnabled)
            return;

        Handheld.Vibrate();
#endif
    }
}