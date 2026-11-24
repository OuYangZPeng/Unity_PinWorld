using UnityEngine;

[DisallowMultipleComponent]
[ExecuteInEditMode]
public class LightmappedObject : MonoBehaviour
{
	private Renderer _renderer;

	[SerializeField]
	private Texture2D _scaledTexture;

	[SerializeField]
	private Vector4 _scaledScaleOffset;

	[SerializeField]
	[HideInInspector]
	private bool _cached;

	private MaterialPropertyBlock _propertyBlock;

	private static readonly int _LIGHTMAP;

	private static readonly int _LIGHTMAP_ST;

	public Renderer m_renderer => null;

	public Texture2D m_scaledTexture => null;

	public bool m_cached => false;

	private void Awake()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	public void CacheOriginalLightmap()
	{
	}

	public void SetScaledTexture(Texture2D scaledTexture)
	{
	}

	public void SetScaledTexture(Texture2D scaledTexture, Vector4 scaleOffset)
	{
	}

	private void ApplyLightmap(Texture2D texture, Vector4 scaleOffset)
	{
	}

	public void FixDarkTexture()
	{
	}
}
