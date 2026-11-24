using UnityEngine;
using UnityEngine.Serialization;

[DisallowMultipleComponent]
[RequireComponent(typeof(MeshFilter))]
public sealed class BackgroundBlurVolume : MonoBehaviour
{
	private static readonly int MAX_BLUR_DISTANCE_ID;

	[FormerlySerializedAs("disableMeshRenderer")]
	[SerializeField]
	private bool _disableMeshRenderer;

	[FormerlySerializedAs("maxBlurDistance")]
	[Header("Blur")]
	[SerializeField]
	[Min(0.01f)]
	private float _maxBlurDistance;

	[FormerlySerializedAs("blurRadius")]
	[SerializeField]
	[Range(0f, 8f)]
	private float _blurRadius;

	[Header("Camera Bounds")]
	[FormerlySerializedAs("expandToContainCamera")]
	[SerializeField]
	private bool _expandToContainCamera;

	[FormerlySerializedAs("cameraRadius")]
	[SerializeField]
	[Min(0.01f)]
	private float _cameraRadius;

	private BackgroundBlurVolume _previousVolume;

	private MeshFilter _meshFilter;

	private Transform _cameraTransform;

	private Vector3 _initialPosition;

	private Quaternion _initialRotation;

	private Vector3 _initialScale;

	private float _initialRadius;

	private bool _hadMeshRenderer;

	private Transform _transform;

	private LocalGameSettings _gameSettings;

	public Vector3 m_initialPosition => default;

	public Quaternion m_initialRotation => default;

	public Vector3 m_initialScale => default;

	public Mesh m_mesh => null;

	public float m_blurRadius => 0f;

	public bool m_isActive => false;

	private void Awake()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private bool IsDOFEnabled()
	{
		return false;
	}

	private void OnDepthOfFieldChanged(bool dofEnabled)
	{
	}

	public void SetTransform(Vector3 pos, Quaternion rot, Vector3 scale)
	{
	}

	public void SetTransform(Transform t)
	{
	}

	private void LateUpdate()
	{
	}

	internal void WriteProperties(MaterialPropertyBlock propertyBlock)
	{
	}
}
