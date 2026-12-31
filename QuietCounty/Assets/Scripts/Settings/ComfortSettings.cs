using UnityEngine;

// Every player-facing option, saved on the headset. The in-headset menu edits these.
public static class ComfortSettings
{
    public static readonly float[] Speeds = { 1.2f, 2f, 2.8f };
    public static readonly float[] SnapAngles = { 30f, 45f, 90f };
    public static readonly float[] TurnRates = { 60f, 90f, 135f };
    public static readonly string[] VignetteNames = { "Off", "Light", "Medium", "Strong" };
    public static readonly string[] HapticNames = { "Off", "Low", "Full" };
    public static readonly float[] SeatedOffsets = { 0f, 0.25f, 0.45f };

    public static bool Teleport { get => Int("teleport", 0, 2) == 1; set => Put("teleport", value ? 1 : 0); }
    public static bool SnapTurn { get => Int("snap", 1, 2) == 1; set => Put("snap", value ? 1 : 0); }
    public static bool HandDirected { get => Int("handDirected", 0, 2) == 1; set => Put("handDirected", value ? 1 : 0); }
    public static int SpeedIndex { get => Int("speed", 1, Speeds.Length); set => Put("speed", Wrap(value, Speeds.Length)); }
    public static int SnapIndex { get => Int("snapAngle", 1, SnapAngles.Length); set => Put("snapAngle", Wrap(value, SnapAngles.Length)); }
    public static int TurnRateIndex { get => Int("turnRate", 1, TurnRates.Length); set => Put("turnRate", Wrap(value, TurnRates.Length)); }
    public static int Vignette { get => Int("vignette", 2, VignetteNames.Length); set => Put("vignette", Wrap(value, VignetteNames.Length)); }
    public static int HapticLevel { get => Int("haptics", 2, HapticNames.Length); set => Put("haptics", Wrap(value, HapticNames.Length)); }
    public static int SeatedIndex { get => Int("seated", 0, SeatedOffsets.Length); set => Put("seated", Wrap(value, SeatedOffsets.Length)); }

    public static float Speed => Speeds[SpeedIndex];
    public static float SnapAngle => SnapAngles[SnapIndex];
    public static float SmoothTurnRate => TurnRates[TurnRateIndex];
    public static float SeatedOffset => SeatedOffsets[SeatedIndex];

    public static void ResetToDefaults()
    {
        foreach (var key in new[] { "teleport", "snap", "handDirected", "speed", "snapAngle", "turnRate", "vignette", "haptics", "seated" })
            PlayerPrefs.DeleteKey(key);
    }

    public static void Save() => PlayerPrefs.Save();

    static int Wrap(int value, int count) => (value % count + count) % count;
    static int Int(string key, int fallback, int count) => Mathf.Clamp(PlayerPrefs.GetInt(key, fallback), 0, count - 1);
    static void Put(string key, int value) => PlayerPrefs.SetInt(key, value);
}
