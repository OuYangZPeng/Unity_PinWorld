using UnityEngine;
using UnityEngine.Rendering;

[RequireComponent(typeof(Light))]
[DisallowMultipleComponent]
public sealed class PinWorldAdditionalLight : MonoBehaviour
{
    [SerializeField] private int m_AdditionalLightsShadowResolutionTier = 2;
    [SerializeField] private uint m_RenderingLayers = 1;
    [SerializeField] private Vector2 m_LightCookieSize = Vector2.one;
    [SerializeField] private Vector2 m_LightCookieOffset;
    private Light target;
    private int originalResolution;
    private int originalLayers;
    private float originalCookieSize;

    private void OnEnable()
    {
        if (GraphicsSettings.currentRenderPipeline != null) return;
        target = GetComponent<Light>();
        originalResolution = target.shadowCustomResolution;
        originalLayers = target.renderingLayerMask;
        originalCookieSize = target.cookieSize;
        target.renderingLayerMask = unchecked((int)m_RenderingLayers);
        if (m_AdditionalLightsShadowResolutionTier >= 0 && target.type != LightType.Directional)
            target.shadowCustomResolution = 1024 << Mathf.Clamp(m_AdditionalLightsShadowResolutionTier, 0, 2);
        if (target.type == LightType.Directional && target.cookie != null &&
            m_LightCookieSize.x > 0f && Mathf.Approximately(m_LightCookieSize.x, m_LightCookieSize.y) &&
            m_LightCookieOffset.sqrMagnitude < 0.000001f)
            target.cookieSize = m_LightCookieSize.x;
    }

    private void OnDisable()
    {
        if (target == null) return;
        target.shadowCustomResolution = originalResolution;
        target.renderingLayerMask = originalLayers;
        target.cookieSize = originalCookieSize;
        target = null;
    }
}
