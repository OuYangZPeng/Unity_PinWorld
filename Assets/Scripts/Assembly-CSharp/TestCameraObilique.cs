using UnityEngine;

[RequireComponent(typeof(Camera))]
public class TestCameraObilique : MonoBehaviour
{
	[SerializeField]
	private Transform _tagetObject;

	[SerializeField]
	private Camera _mainCam;

	private Camera _cam;

	private void Awake()
	{
	}

	private void Update()
	{
	}

	private Rect GetObjectRect(Camera camera, Vector3 worldPos, float radius)
	{
		return default;
	}

	private void OnDrawGizmos()
	{
	}
}
