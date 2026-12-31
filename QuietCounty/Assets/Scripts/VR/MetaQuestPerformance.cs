using System.Collections;
using UnityEngine;

// Meta XR Core SDK settings for Quest 3 family headsets. Tracking and input stay on OpenXR.
public class MetaQuestPerformance : MonoBehaviour
{
    public float refreshRate = 72f;

    IEnumerator Start()
    {
        var manager = gameObject.AddComponent<OVRManager>();
        yield return null;
        yield return null; // let the headset connect before changing settings
        manager.trackingOriginType = OVRManager.TrackingOrigin.FloorLevel;
        OVRManager.foveatedRenderingLevel = OVRManager.FoveatedRenderingLevel.High;
        OVRManager.useDynamicFoveatedRendering = true;
        OVRManager.suggestedCpuPerfLevel = OVRManager.ProcessorPerformanceLevel.SustainedHigh;
        OVRManager.suggestedGpuPerfLevel = OVRManager.ProcessorPerformanceLevel.SustainedHigh;
        if (OVRManager.display != null) OVRManager.display.displayFrequency = refreshRate;
    }
}
