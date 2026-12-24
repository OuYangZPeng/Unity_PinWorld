using System.Collections.Generic;
using UnityEngine;

public sealed class PinWorldVolume : MonoBehaviour
{
    [SerializeField] private bool m_IsGlobal;
    [SerializeField] private float priority;
    [SerializeField, Range(0f, 1f)] private float weight = 1f;
    [SerializeField] private bool colorGrading;
    [SerializeField] private float exposure;
    [SerializeField] private float contrast;
    [SerializeField] private AnimationCurve master;
    [SerializeField] private AnimationCurve red;
    [SerializeField] private AnimationCurve green;
    [SerializeField] private AnimationCurve blue;
    [SerializeField] private bool depthOfField;
    [SerializeField] private Vector4 focus;
    [SerializeField] private Vector4 lens;

    internal static readonly List<PinWorldVolume> Active = new List<PinWorldVolume>();
    private Texture2D colorRamp;
    internal float Priority => priority;
    internal float Weight => m_IsGlobal ? Mathf.Clamp01(weight) : 0f;
    internal bool ColorGrading => colorGrading;
    internal bool DepthOfField => depthOfField;
    internal Vector4 Focus => focus;
    internal Vector4 Lens => lens;
    internal Vector2 Adjustment => new Vector2(exposure, contrast);

    private void OnEnable() => Active.Add(this);
    private void OnDisable()
    {
        Active.Remove(this);
        if (colorRamp != null) Destroy(colorRamp);
        colorRamp = null;
    }

    internal Texture2D GetColorRamp()
    {
        if (colorRamp != null) return colorRamp;
        const int resolution = 256;
        colorRamp = new Texture2D(resolution, 1, TextureFormat.RGBA32, false, true)
        {
            hideFlags = HideFlags.DontSave,
            wrapMode = TextureWrapMode.Clamp,
            filterMode = FilterMode.Bilinear
        };
        var pixels = new Color[resolution];
        for (int i = 0; i < resolution; i++)
        {
            float input = i / (resolution - 1f);
            float mapped = Evaluate(master, input);
            pixels[i] = new Color(Evaluate(red, mapped), Evaluate(green, mapped), Evaluate(blue, mapped));
        }
        colorRamp.SetPixels(pixels);
        colorRamp.Apply(false, true);
        return colorRamp;
    }

    private static float Evaluate(AnimationCurve curve, float input) =>
        curve != null && curve.length > 0 ? curve.Evaluate(input) : input;
}
