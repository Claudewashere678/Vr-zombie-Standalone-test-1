using UnityEngine;

// Narrows the view during artificial motion. Also provides the short blink used by teleport.
public class ComfortVignette : MonoBehaviour
{
    public Renderer shell; // sphere around the head using the QuietCounty/Vignette shader

    static readonly float[] innerDegrees = { 90f, 45f, 36f, 27f };
    const float Feather = 14f, Open = 90f, BlinkSeconds = 0.18f;
    static readonly int InnerId = Shader.PropertyToID("_Inner"), FeatherId = Shader.PropertyToID("_Feather");

    Material material;
    float amount, blink;
    bool moving;

    void Awake()
    {
        material = shell.material;
        shell.enabled = false;
    }

    public void SetMoving(bool value) => moving = value;
    public void Blink() => blink = BlinkSeconds;

    void LateUpdate()
    {
        int level = ComfortSettings.Vignette;
        amount = Mathf.MoveTowards(amount, moving && level > 0 ? 1f : 0f, Time.deltaTime * (moving ? 8f : 4f));
        float inner = Mathf.Lerp(Open, innerDegrees[level], amount);
        if (blink > 0f)
        {
            blink -= Time.deltaTime;
            inner = Mathf.Lerp(inner, -Feather, Mathf.Clamp01(blink / BlinkSeconds));
        }
        shell.enabled = inner < Open - 1f;
        material.SetFloat(InnerId, inner * Mathf.Deg2Rad);
        material.SetFloat(FeatherId, Feather * Mathf.Deg2Rad);
    }
}
