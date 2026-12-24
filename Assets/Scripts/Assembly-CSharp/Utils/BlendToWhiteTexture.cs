using UnityEngine;

namespace Utils
{
    [RequireComponent(typeof(Renderer))]
    public class BlendToWhiteTexture : MonoBehaviour
    {
        [SerializeField] private bool _copyColoredMaterialsAtStart;
        [SerializeField] private Material[] _coloredMaterials;
        [SerializeField] private Material[] _grayMaterials;
        [SerializeField] private Shader _blendShader;
        [SerializeField] private bool _enableEmissionKeyword;
        [SerializeField, Range(0f, 1f)] private float _blendFactor = 1f;

        private static readonly int BlendFactor = Shader.PropertyToID("_BlendFactor");
        private Renderer target;
        private Material[] colored;
        private Material[] gray;
        private Material[] blended;
        private float appliedFactor = -1f;

        public float m_blendFactor { get => _blendFactor; set => SetBlendValue(value); }

        private void Awake() { Initialize(); }
        private void OnEnable() { Apply(); }
        private void Update() { if (_blendFactor != appliedFactor) Apply(); }
        private void OnDidApplyAnimationProperties() { Apply(); }

        public Material[] GetColoredMaterials()
        {
            Initialize();
            return colored;
        }

        internal void UseColoredMaterials(Material[] materials)
        {
            Initialize();
            ReleaseBlendMaterials();
            colored = materials;
            Apply();
        }

        public void SetBlendValue(float blendValue)
        {
            _blendFactor = Mathf.Clamp01(blendValue);
            if (isActiveAndEnabled) Apply();
        }

        private void Initialize()
        {
            if (target != null) return;
            target = GetComponent<Renderer>();
            var original = target.sharedMaterials;
            colored = _copyColoredMaterialsAtStart || _coloredMaterials == null || _coloredMaterials.Length == 0
                ? original : FillSlots(_coloredMaterials, original);
            gray = _grayMaterials == null || _grayMaterials.Length == 0 ? original : FillSlots(_grayMaterials, original);
        }

        private static Material[] FillSlots(Material[] sources, Material[] originals)
        {
            var result = new Material[originals.Length];
            for (int i = 0; i < result.Length; i++)
            {
                var selected = sources[Mathf.Min(i, sources.Length - 1)];
                result[i] = selected != null ? selected : originals[i];
            }
            return result;
        }

        private void Apply()
        {
            Initialize();
            appliedFactor = Mathf.Clamp01(_blendFactor);
            if (appliedFactor >= 1f || appliedFactor <= 0f || _blendShader == null || !_blendShader.isSupported)
            {
                target.sharedMaterials = appliedFactor >= 0.5f ? colored : gray;
                return;
            }

            if (blended == null)
            {
                blended = new Material[colored.Length];
                for (int i = 0; i < colored.Length; i++)
                {
                    if (colored[i] == null || gray[i] == null || colored[i] == gray[i])
                    {
                        blended[i] = colored[i] != null ? colored[i] : gray[i];
                        continue;
                    }
                    var material = new Material(_blendShader) { hideFlags = HideFlags.DontSave };
                    CopySurface(material, colored[i], "_ColorTex", "_ColorTint");
                    CopySurface(material, gray[i], "_GrayTex", "_GrayTint");
                    if (_enableEmissionKeyword && colored[i].HasProperty("_EmissionMap") && colored[i].HasProperty("_EmissionColor"))
                    {
                        material.SetTexture("_EmissionMap", colored[i].GetTexture("_EmissionMap"));
                        material.SetColor("_EmissionColor", colored[i].GetColor("_EmissionColor"));
                        material.EnableKeyword("_EMISSION");
                    }
                    blended[i] = material;
                }
            }
            for (int i = 0; i < blended.Length; i++)
                if (blended[i] != null && blended[i] != colored[i] && blended[i] != gray[i])
                    blended[i].SetFloat(BlendFactor, appliedFactor);
            target.sharedMaterials = blended;
        }

        private static void CopySurface(Material destination, Material source, string textureSlot, string tintSlot)
        {
            bool legacy = source.HasProperty("_MainTex") && source.GetTexture("_MainTex") != null;
            string texture = legacy ? "_MainTex" : "_BaseMap";
            string color = legacy || !source.HasProperty("_BaseColor") ? "_Color" : "_BaseColor";
            if (source.HasProperty(texture))
            {
                var map = source.GetTexture(texture);
                if (map != null) destination.SetTexture(textureSlot, map);
                destination.SetTextureScale(textureSlot, source.GetTextureScale(texture));
                destination.SetTextureOffset(textureSlot, source.GetTextureOffset(texture));
            }
            if (source.HasProperty(color)) destination.SetColor(tintSlot, source.GetColor(color));
        }

        private void OnDestroy() { ReleaseBlendMaterials(); }

        private void ReleaseBlendMaterials()
        {
            if (blended == null) return;
            for (int i = 0; i < blended.Length; i++)
                if (blended[i] != null && blended[i] != colored[i] && blended[i] != gray[i]) Destroy(blended[i]);
            blended = null;
        }
    }
}
