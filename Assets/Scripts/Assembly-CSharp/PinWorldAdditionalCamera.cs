using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

[RequireComponent(typeof(Camera))]
[DisallowMultipleComponent]
public sealed class PinWorldAdditionalCamera : MonoBehaviour
{
    [SerializeField] private bool m_RenderShadows = true;
    [SerializeField] private int m_RequiresDepthTextureOption = 2;
    [SerializeField] private LayerMask m_VolumeLayerMask;
    [SerializeField] private bool m_RenderPostProcessing;
    [SerializeField] private Shader postShader;

    private Camera target;
    private Material material;
    private bool addedDepth;
    private bool changedView;
    private float previousShadowDistance;
    private readonly List<PinWorldVolume> volumes = new List<PinWorldVolume>();

    private void OnEnable()
    {
        if (GraphicsSettings.currentRenderPipeline != null) return;
        target = GetComponent<Camera>();
        if (m_RequiresDepthTextureOption != 0 && (target.depthTextureMode & DepthTextureMode.Depth) == 0)
        {
            target.depthTextureMode |= DepthTextureMode.Depth;
            addedDepth = true;
        }
    }

    private void OnPreRender()
    {
        if (target == null || m_RenderShadows || changedView) return;
        changedView = true;
        previousShadowDistance = QualitySettings.shadowDistance;
        QualitySettings.shadowDistance = 0f;
    }

    private void OnPostRender() => RestoreShadows();

    private void RestoreShadows()
    {
        if (!changedView) return;
        QualitySettings.shadowDistance = previousShadowDistance;
        changedView = false;
    }

    private void OnDisable()
    {
        RestoreShadows();
        if (target != null && addedDepth) target.depthTextureMode &= ~DepthTextureMode.Depth;
        addedDepth = false;
        if (material != null) Destroy(material);
        material = null;
        target = null;
    }

    private void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        if (!m_RenderPostProcessing || postShader == null || !postShader.isSupported)
        {
            Graphics.Blit(source, destination);
            return;
        }

        volumes.Clear();
        foreach (var volume in PinWorldVolume.Active)
            if (volume.Weight > 0f && (m_VolumeLayerMask.value & (1 << volume.gameObject.layer)) != 0)
                volumes.Add(volume);
        volumes.Sort((a, b) => a.Priority.CompareTo(b.Priority));
        RenderTexture current = source;
        try
        {
            foreach (var volume in volumes)
            {
                if (!volume.ColorGrading && !volume.DepthOfField) continue;
                if (material == null) material = new Material(postShader) { hideFlags = HideFlags.DontSave };
                material.SetVector("_VolumeMix", new Vector4(volume.ColorGrading ? volume.Weight : 0f,
                    volume.DepthOfField ? volume.Weight : 0f, volume.Adjustment.x, volume.Adjustment.y));
                material.SetVector("_Focus", volume.Focus);
                material.SetVector("_Lens", volume.Lens);
                if (volume.ColorGrading) material.SetTexture("_ColorRamp", volume.GetColorRamp());
                var descriptor = source.descriptor;
                descriptor.depthBufferBits = 0;
                descriptor.msaaSamples = 1;
                var next = RenderTexture.GetTemporary(descriptor);
                try { Graphics.Blit(current, next, material); }
                catch { RenderTexture.ReleaseTemporary(next); throw; }
                if (current != source) RenderTexture.ReleaseTemporary(current);
                current = next;
            }
            Graphics.Blit(current, destination);
        }
        finally
        {
            if (current != source) RenderTexture.ReleaseTemporary(current);
        }
    }
}
