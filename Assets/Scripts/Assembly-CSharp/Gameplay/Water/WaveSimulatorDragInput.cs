using System.Collections.Generic;
using UnityEngine;

namespace Gameplay.Water
{
	[DefaultExecutionOrder(-1)]
	public class WaveSimulatorDragInput : MonoBehaviour
	{
		private class DragObjectInfo
		{
			public Vector3 m_prevPosition;

			public float m_objectRadius;
		}

		[SerializeField]
		private WaveSimulator _waveSimulator;

		[SerializeField]
		private LayerMask _waterLayerMask;

		[SerializeField]
		private float _strength;

		[SerializeField]
		private float _restoreDragObjectStrength;

		[Min(0f)]
		[SerializeField]
		private float _objectSizeScale;

		private BaseObjectsPanel _objectsPanel;

		private static readonly Collider[] _COLLIDERS;

		private Transform _dragObject;

		private readonly Dictionary<Transform, DragObjectInfo> _dragObjectInfos;

		private readonly DragObjectInfo _currentDragObjectInfo;

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void OnObjectsPanelStateChanged(BaseObjectsPanel.State prevState, BaseObjectsPanel.State newState)
		{
		}

		private void OnInputUpdate()
		{
		}

		private void UpdateDragObject(Transform dragObject, DragObjectInfo dragObjectInfo, float waveStrength)
		{
		}
	}
}
