using UnityEngine;

namespace Water
{
	public class WaterMeshGenerator : MonoBehaviour
	{
		[SerializeField]
		private MeshFilter _meshFilter;

		[Min(2f)]
		[SerializeField]
		private int _resolution;

		[Min(0.0001f)]
		[SerializeField]
		private float _planeSize;

		private void Generate()
		{
		}

		private Mesh GenerateMesh(int resolution, float planeSize)
		{
			return null;
		}
	}
}
