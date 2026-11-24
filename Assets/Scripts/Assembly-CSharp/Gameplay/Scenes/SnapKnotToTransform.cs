using System;
using UnityEngine;
using UnityEngine.Splines;

namespace Gameplay.Scenes
{
	[ExecuteInEditMode]
	public class SnapKnotToTransform : MonoBehaviour
	{
		public enum UpdateMode
		{
			None = 0,
			InEditor = 1,
			InPlayMode = 2,
			Always = 3
		}

		[Serializable]
		public class SnapInfo
		{
			public int m_splineIndex;

			public int m_knotIndex;

			public Transform m_transformPos;

			public Transform m_transformTangentIn;

			public Transform m_transformTangentOut;
		}

		[SerializeField]
		private UpdateMode _updateMode;

		[SerializeField]
		private bool _forceUpdateOnStartPlay;

		[SerializeField]
		private SplineContainer _splineContainer;

		[SerializeField]
		private SnapInfo[] _snapInfos;

		private void Start()
		{
		}

		private void UpdateInternal()
		{
		}

		private void Update()
		{
		}
	}
}
