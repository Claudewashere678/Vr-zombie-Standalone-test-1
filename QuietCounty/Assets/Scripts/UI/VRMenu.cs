using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;
using UnityEngine.XR;

// In-headset settings. Left menu button opens it; stick selects and changes; A or trigger confirms.
public class VRMenu : MonoBehaviour
{
    public Transform head;
    public bool IsOpen => canvas != null && canvas.gameObject.activeSelf;

    // Also true on the closing frame, so the B press that closes the menu does nothing else.
    public bool BlocksInput => IsOpen || Time.frameCount == closedFrame;
    int closedFrame = -1;

    class Row
    {
        public string label;
        public Func<string> value;
        public Action<int> change;
    }

    readonly List<Row> rows = new List<Row>();
    Canvas canvas;
    Text text;
    int selected;
    bool stickReady = true;

    void Awake()
    {
        Add("Movement", () => ComfortSettings.Teleport ? "Teleport" : "Smooth", d => ComfortSettings.Teleport = !ComfortSettings.Teleport);
        Add("Walk toward", () => ComfortSettings.HandDirected ? "Left hand" : "Head", d => ComfortSettings.HandDirected = !ComfortSettings.HandDirected);
        Add("Walk speed", () => ComfortSettings.Speed.ToString("0.0") + " m/s", d => ComfortSettings.SpeedIndex += d);
        Add("Turning", () => ComfortSettings.SnapTurn ? "Snap" : "Smooth", d => ComfortSettings.SnapTurn = !ComfortSettings.SnapTurn);
        Add("Snap angle", () => ComfortSettings.SnapAngle + " deg", d => ComfortSettings.SnapIndex += d);
        Add("Smooth turn speed", () => ComfortSettings.SmoothTurnRate + " deg/s", d => ComfortSettings.TurnRateIndex += d);
        Add("Comfort vignette", () => ComfortSettings.VignetteNames[ComfortSettings.Vignette], d => ComfortSettings.Vignette += d);
        Add("Vibration", () => ComfortSettings.HapticNames[ComfortSettings.HapticLevel], d => ComfortSettings.HapticLevel += d);
        Add("Seated height boost", () => "+" + ComfortSettings.SeatedOffset.ToString("0.00") + " m", d => ComfortSettings.SeatedIndex += d);
        Add("Reset to defaults", () => "", d => ComfortSettings.ResetToDefaults());
        Add("Close", () => "", d => Close());
        Build();
    }

    void Add(string label, Func<string> value, Action<int> change) =>
        rows.Add(new Row { label = label, value = value, change = change });

    void Build()
    {
        var root = new GameObject("Settings Menu", typeof(Canvas));
        canvas = root.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        var rect = (RectTransform)root.transform;
        rect.sizeDelta = new Vector2(640, 600);
        rect.localScale = Vector3.one * 0.0015f;

        // Draw on top so a nearby wall can never hide the menu.
        var onTop = new Material(Canvas.GetDefaultCanvasMaterial());
        onTop.SetInt("unity_GUIZTestMode", (int)CompareFunction.Always);

        var back = Child<Image>("Background", rect, Vector2.zero);
        back.color = new Color(0.05f, 0.06f, 0.07f, 0.94f);
        back.material = onTop;

        text = Child<Text>("Rows", rect, new Vector2(-60, -40));
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = 30;
        text.lineSpacing = 1.2f;
        text.supportRichText = true;
        text.color = Color.white;
        text.material = onTop;
        root.SetActive(false);
    }

    static T Child<T>(string name, RectTransform parent, Vector2 sizeDelta) where T : Component
    {
        var go = new GameObject(name, typeof(RectTransform));
        var rect = (RectTransform)go.transform;
        rect.SetParent(parent, false);
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.sizeDelta = sizeDelta;
        return go.AddComponent<T>();
    }

    void Update()
    {
        if (ControllerInput.Menu.WasPressedThisFrame())
        {
            if (IsOpen) Close(); else Open();
            Haptics.Confirm(XRNode.LeftHand);
            return;
        }
        if (!IsOpen) return;
        if (ControllerInput.Back.WasPressedThisFrame()) { Close(); return; }

        Vector2 stick = ControllerInput.Move.ReadValue<Vector2>();
        if (stick.magnitude < 0.3f) stickReady = true;
        else if (stickReady && stick.magnitude > 0.7f)
        {
            stickReady = false;
            if (Mathf.Abs(stick.y) > Mathf.Abs(stick.x))
                selected = (selected + (stick.y > 0 ? -1 : 1) + rows.Count) % rows.Count;
            else if (selected < rows.Count - 2) // Reset and Close need a button press
                rows[selected].change(stick.x > 0 ? 1 : -1);
            Haptics.Tick(XRNode.LeftHand);
            Redraw();
        }

        if (ControllerInput.Confirm.WasPressedThisFrame() || ControllerInput.Trigger.WasPressedThisFrame())
        {
            rows[selected].change(1);
            Haptics.Confirm(XRNode.RightHand);
            Redraw();
        }
    }

    void Open()
    {
        Vector3 forward = Vector3.ProjectOnPlane(head.forward, Vector3.up);
        if (forward.sqrMagnitude < 0.01f) forward = Vector3.forward;
        forward.Normalize();
        canvas.transform.SetPositionAndRotation(head.position + forward * 1.4f, Quaternion.LookRotation(forward, Vector3.up));
        selected = 0;
        stickReady = false;
        canvas.gameObject.SetActive(true);
        Redraw();
    }

    void Close()
    {
        canvas.gameObject.SetActive(false);
        closedFrame = Time.frameCount;
        ComfortSettings.Save();
    }

    void Redraw()
    {
        var sb = new StringBuilder("<b>QUIET COUNTY  SETTINGS</b>\n\n");
        for (int i = 0; i < rows.Count; i++)
        {
            string value = rows[i].value();
            string line = value.Length > 0 ? rows[i].label + ":  " + value : rows[i].label;
            sb.AppendLine(i == selected ? "<color=#ffd24a>> " + line + "</color>" : "   " + line);
        }
        sb.Append("\n<size=22>Left stick: choose / change   A: select   B: close</size>");
        text.text = sb.ToString();
    }

    void OnApplicationPause(bool paused)
    {
        if (paused) ComfortSettings.Save();
    }
}
