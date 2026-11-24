using System.Collections.Generic;
using UnityEngine;

namespace Gameplay.Components
{
	public class CollisionPenetrationHandler : MonoBehaviour
	{
		[SerializeField]
		private bool _debugAlwaysUpdate;

		public readonly Message<float> m_onInsideDistanceChanged;

		public readonly Message m_onBeforeFirstCollisionEnter;

		public readonly Message m_onAfterCollisionExit;

		public readonly Message<Collision> m_onAnyCollisionEnter;

		private float _insideDistance;

		private bool _penetrate;

		private readonly List<Collider> _selfColliders;

		private readonly List<Collider> _colliders;

		private CollisionPenetrationSliceUpdater _sliceUpdater;

		public int m_collidersCount => 0;

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void OnCollisionEnter(Collision other)
		{
		}

		private void OnCollisionExit(Collision other)
		{
		}

		private void FixedUpdate()
		{
		}

		public void SlicedFixedUpdate()
		{
		}
	}
}
