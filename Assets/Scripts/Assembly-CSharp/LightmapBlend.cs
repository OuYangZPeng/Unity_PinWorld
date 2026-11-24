using UnityEngine;

[DisallowMultipleComponent]
[ExecuteInEditMode]
public class LightmapBlend : MonoBehaviour
{
	private Renderer _renderer;

	[SerializeField]
	private Texture2D _lightmap2;

	[SerializeField]
	private Vector4 _scaleOffset;

	[SerializeField]
	[Range(0f, 1f)]
	private float _blendFactor;

	private MaterialPropertyBlock _propertyBlock;

	private static readonly int _LIGHTMAP2;

	private static readonly int _LIGHTMAP2_ST;

	private static readonly int _LIGHTMAP_BLEND;

	public Renderer m_renderer => null;

	public Texture2D m_lightmap2 => null;

	public float m_blendFactor
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void ApplyLightmap(Texture2D texture, Vector4 scaleOffset)
	{
	}

	public void SetBlendFactor(float value)
	{
	}

	private void ApplyBlendFactor(float value)
	{
	}

	public void FixDarkTexture()
	{
	}
}
