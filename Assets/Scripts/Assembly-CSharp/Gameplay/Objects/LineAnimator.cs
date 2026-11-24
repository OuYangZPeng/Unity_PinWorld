using System.Collections.Generic;
using PathCreation;
using UnityEngine;

namespace Gameplay.Objects
{
	[ExecuteInEditMode]
	[RequireComponent(typeof(PathCreator))]
	[RequireComponent(typeof(MeshFilter))]
	[RequireComponent(typeof(MeshRenderer))]
	public class LineAnimator : MonoBehaviour
	{
		public enum LockMode
		{
			None = 0,
			Difference = 1,
			Percent = 2
		}

		public readonly struct CurvePoint
		{
			public readonly Vector3 m_point;

			public readonly Vector3 m_tangent;

			public readonly Vector3 m_normal;

			public CurvePoint(Vector3 point, Vector3 tangent, Vector3 normal)
			{
				m_point = default;
				m_tangent = default;
				m_normal = default;
			}
		}

		public enum PlayMode
		{
			Once = 0,
			Loop = 1
		}

		public readonly Message<LineAnimator> m_onComplete;

		[CustomInspector("DrawDelayA", 18)]
		public float m_delayA;

		[CustomInspector("DrawDelayB", 18)]
		public float m_delayB;

		[CustomInspector("DrawDurationA", 18)]
		public float m_durationA;

		[CustomInspector("DrawDurationB", 18)]
		public float m_durationB;

		[Min(0.0001f)]
		public float m_hideDuration;

		public AnimationCurve m_curveA;

		public AnimationCurve m_curveB;

		public Color m_colorA;

		public Color m_colorB;

		[Min(0.001f)]
		public float m_radius;

		[Min(3f)]
		public int m_vertsCount;

		[Min(1f)]
		public int m_sphereSegmentCount;

		public bool m_playOnEnable;

		public PlayMode m_playMode;

		public Material m_material;

		public MeshFilter[] m_replicatedMeshFilters;

		private MeshFilter _meshFilter;

		private MeshRenderer _meshRenderer;

		private PathCreator _spline;

		private float _currentTime;

		private float _timeA;

		private float _timeB;

		private float _hideTime;

		private PlayMode _currentPlayMode;

		private bool _isPlaying;

		private readonly List<CurvePoint> _curvePoints;

		private readonly List<float> _distances;

		private readonly List<Vector3> _bentVertices;

		private readonly List<Color> _bentColors;

		private readonly List<int> _bentTriangleIndices;

		private Mesh _mesh;

		[CustomInspector("PlayOnceInspector", 60)]
		[SerializeField]
		private bool _debugPlayOnce;

		[SerializeField]
		private bool _animateInEditMode;

		private readonly List<LineAnimator> _tmpLineAnimators;

		private static readonly int[] EMPTY_TRIANGLES;

		public bool m_isPlaying => false;

		private void Awake()
		{
		}

		private void CreateMeshIfNeed()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		public void ResetTime()
		{
		}

		public void Play()
		{
		}

		public void Play(PlayMode mode)
		{
		}

		public void PlayRecursive()
		{
		}

		public void PlayRecursive(PlayMode mode)
		{
		}

		public void Stop()
		{
		}

		private void StopRecursive()
		{
		}

		private void Update()
		{
		}

		private void Control(float dt)
		{
		}

		private void GenerateMesh(float timeStart, float timeEnd, float radius)
		{
		}

		public void Compute(List<CurvePoint> points, List<float> distances, float radius, float start, float end)
		{
		}

		private void AddHalfSphere(float radius, int sphereSegmentCount, int shapeVertCount, CurvePoint point, bool invert, List<Vector3> resPositions)
		{
		}

		private void CalcCircleBend(CurvePoint point, float radius, int lineCount, List<Vector3> resPositions)
		{
		}

		public static void MeshUpdate(Mesh mesh, List<int> triangles = null, List<Vector3> vertices = null, List<Vector3> normals = null, List<Vector2> uv = null, List<Color> colors = null)
		{
		}
	}
}
