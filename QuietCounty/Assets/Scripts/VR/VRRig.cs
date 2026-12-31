using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR;
using UnityEngine.XR;

public class VRRig : MonoBehaviour
{
    public Transform head, leftHand, rightHand, leftAim, rightAim;

    void Awake()
    {
        Track(head, "<XRHMD>/centerEye");
        Track(leftHand, "<XRController>{LeftHand}/device");
        Track(rightHand, "<XRController>{RightHand}/device");
        Track(leftAim, "<XRController>{LeftHand}/pointer");
        Track(rightAim, "<XRController>{RightHand}/pointer");
    }

    void Start()
    {
        var inputs = new List<XRInputSubsystem>();
        SubsystemManager.GetSubsystems(inputs);
        foreach (var s in inputs) s.TrySetTrackingOriginMode(TrackingOriginModeFlags.Floor);
    }

    static void Track(Transform target, string prefix)
    {
        var position = new InputAction(binding: prefix + "Position", expectedControlType: "Vector3");
        var rotation = new InputAction(binding: prefix + "Rotation", expectedControlType: "Quaternion");
        position.Enable();
        rotation.Enable();
        var driver = target.gameObject.AddComponent<TrackedPoseDriver>();
        driver.positionInput = new InputActionProperty(position);
        driver.rotationInput = new InputActionProperty(rotation);
    }
}
