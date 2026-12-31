using UnityEngine;
using UnityEngine.XR;

[RequireComponent(typeof(CharacterController))]
public class VRLocomotion : MonoBehaviour
{
    public Transform offset, head, leftAim, rightAim;
    public LineRenderer arc;
    public ComfortVignette vignette;
    public VRMenu menu;

    CharacterController body;
    Vector3 target;
    float fall, nextBump, appliedSeatedOffset;
    bool turnReady = true, aiming, hasTarget;

    void Awake()
    {
        body = GetComponent<CharacterController>();
        body.minMoveDistance = 0f; // tiny head movements must not be ignored
        arc.enabled = false;
    }

    void Update()
    {
        ApplySeatedOffset();
        bool grounded = body.isGrounded;
        FollowHead();

        bool active = !menu.BlocksInput;
        if (active) ReadButtons();
        Vector2 right = active ? ControllerInput.Turn.ReadValue<Vector2>() : Vector2.zero;
        bool turning = false;
        Vector3 velocity = Vector3.zero;

        if (!active || !ComfortSettings.Teleport) CancelAim();
        if (ComfortSettings.Teleport && active) Teleport(right.y);
        // No turning while aiming, so a diagonal stick push cannot rotate the view.
        if (!aiming) turning = Turn(right.x);

        if (active && !ComfortSettings.Teleport)
        {
            Vector2 s = ControllerInput.Move.ReadValue<Vector2>();
            if (s.magnitude > 0.15f)
            {
                Transform guide = ComfortSettings.HandDirected ? leftAim : head;
                Vector3 forward = Vector3.ProjectOnPlane(guide.forward, Vector3.up);
                if (forward.sqrMagnitude < 0.01f) forward = Vector3.ProjectOnPlane(head.forward, Vector3.up);
                Quaternion heading = Quaternion.LookRotation(forward.normalized, Vector3.up);
                velocity = heading * new Vector3(s.x, 0, s.y) * ComfortSettings.Speed;
            }
        }

        fall = grounded ? -1f : fall + Physics.gravity.y * Time.deltaTime;
        CollisionFlags hit = body.Move((velocity + Vector3.up * fall) * Time.deltaTime);
        bool moving = velocity.sqrMagnitude > 0.01f;
        vignette.SetMoving(moving || turning);
        if (moving && (hit & CollisionFlags.Sides) != 0 && Time.time > nextBump)
        {
            nextBump = Time.time + 0.5f;
            Haptics.Tick(XRNode.LeftHand);
        }
    }

    void ApplySeatedOffset()
    {
        float wanted = ComfortSettings.SeatedOffset;
        offset.localPosition += Vector3.up * (wanted - appliedSeatedOffset);
        appliedSeatedOffset = wanted;
    }

    // The capsule follows the real head. If a wall blocks it, the view is pushed back.
    void FollowHead()
    {
        Vector3 delta = head.position - transform.position;
        delta.y = 0;
        body.height = Mathf.Clamp(head.position.y - transform.position.y + 0.1f, 0.6f, 2.1f);
        body.center = Vector3.up * (body.height * 0.5f + body.skinWidth);
        body.Move(delta);
        offset.position -= delta;
    }

    void ReadButtons()
    {
        if (ControllerInput.ToggleMove.WasPressedThisFrame())
        {
            ComfortSettings.Teleport = !ComfortSettings.Teleport;
            Haptics.Confirm(XRNode.LeftHand);
        }
        if (ControllerInput.CycleSpeed.WasPressedThisFrame())
        {
            ComfortSettings.SpeedIndex++;
            Haptics.Confirm(XRNode.LeftHand);
        }
        if (ControllerInput.Back.WasPressedThisFrame())
        {
            ComfortSettings.SnapTurn = !ComfortSettings.SnapTurn;
            Haptics.Confirm(XRNode.RightHand);
        }
    }

    bool Turn(float x)
    {
        if (!ComfortSettings.SnapTurn)
        {
            if (Mathf.Abs(x) <= 0.2f) return false;
            Rotate(x * ComfortSettings.SmoothTurnRate * Time.deltaTime);
            return true;
        }
        if (Mathf.Abs(x) < 0.3f) turnReady = true;
        else if (turnReady && Mathf.Abs(x) > 0.7f)
        {
            turnReady = false;
            Rotate(Mathf.Sign(x) * ComfortSettings.SnapAngle);
            Haptics.Tick(XRNode.RightHand);
        }
        return false;
    }

    void Rotate(float degrees)
    {
        transform.RotateAround(head.position, Vector3.up, degrees);
        Physics.SyncTransforms();
    }

    void CancelAim()
    {
        aiming = hasTarget = false;
        arc.enabled = false;
    }

    void Teleport(float stickY)
    {
        if (stickY > 0.7f) aiming = true;
        if (!aiming) return;
        if (stickY > 0.3f) { Aim(); return; }
        bool go = hasTarget;
        CancelAim();
        if (!go) return;
        body.enabled = false;
        transform.position = target;
        body.enabled = true;
        fall = -1f;
        vignette.Blink();
        Haptics.Pulse(XRNode.RightHand, 0.7f, 0.1f);
    }

    void Aim()
    {
        Vector3 point = rightAim.position, velocity = rightAim.forward * 7f;
        bool hadTarget = hasTarget;
        hasTarget = false;
        arc.enabled = true;
        arc.positionCount = 1;
        arc.SetPosition(0, point);
        for (int i = 1; i < 40; i++)
        {
            Vector3 next = point + velocity * 0.05f;
            velocity += Physics.gravity * 0.05f;
            bool hit = Physics.Linecast(point, next, out RaycastHit h, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            if (hit) next = h.point;
            arc.positionCount = i + 1;
            arc.SetPosition(i, next);
            if (hit)
            {
                target = h.point;
                hasTarget = h.normal.y > 0.9f && h.point.y - transform.position.y < 0.3f &&
                    !Physics.CheckCapsule(target + Vector3.up * 0.35f, target + Vector3.up * 1.6f, body.radius,
                        Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
                break;
            }
            point = next;
        }
        arc.material.color = hasTarget ? Color.green : Color.red;
        if (hasTarget && !hadTarget) Haptics.Tick(XRNode.RightHand);
    }
}
