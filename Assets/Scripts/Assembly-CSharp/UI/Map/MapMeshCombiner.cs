using Unity.Mathematics;
using UnityEngine;
#if PINWORLD_ENABLE_UTILS_FMOD_DEPENDENT
using Utils.OptimizeRenderPoly;
#endif

namespace UI.Map
{
	public class MapMeshCombiner : MonoBehaviour
	{
		private struct MyVertex16
		{
			public half4 position;
		}

		private struct MyVertex32
		{
			public float3 position;
		}

		[SerializeField]
		private Camera _camera;

		[SerializeField]
		private Light _mainLight;

		[SerializeField]
		private bool _use16bit;

		[SerializeField]
		private Transform _root;

		[SerializeField]
		private bool _saveMesh;

		[SerializeField]
		private string _savePath;

		[SerializeField]
		private bool _optimizeMesh;

		[SerializeField]
		private bool _optimizeMesh2;

		[SerializeField]
		private bool _simplifyLossless;

		[Range(0f, 1f)]
		[SerializeField]
		private float _simplifyQuality;

#if PINWORLD_ENABLE_UTILS_FMOD_DEPENDENT
		[SerializeField]
		private OptimizeRenderPolySingleObjectHandler _optimizeRenderPolySingleObjectHandler;
#endif

		private Mesh _meshInstance;

		private void Combine()
		{
		}

		private void RemoveUnusedTriangles()
		{
		}

		private void Save()
		{
		}

		private void RemoveUnusedTriangles(Mesh m, float maxAngle)
		{
		}

		private void SaveMeshAtPath(Mesh mesh, string savePath)
		{
		}
	}
}
