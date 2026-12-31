using UnityEngine.XR;

public static class Haptics
{
    static readonly float[] scale = { 0f, 0.5f, 1f };

    public static void Pulse(XRNode hand, float strength = 0.4f, float seconds = 0.05f)
    {
        float amplitude = strength * scale[ComfortSettings.HapticLevel];
        if (amplitude <= 0f) return;
        var device = InputDevices.GetDeviceAtXRNode(hand);
        if (device.isValid && device.TryGetHapticCapabilities(out var caps) && caps.supportsImpulse)
            device.SendHapticImpulse(0, amplitude, seconds);
    }

    public static void Tick(XRNode hand) => Pulse(hand, 0.25f, 0.02f);
    public static void Confirm(XRNode hand) => Pulse(hand, 0.5f, 0.06f);
}
