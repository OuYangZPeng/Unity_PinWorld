using System.Collections.Generic;
using Gameplay.Objects;
using UnityEngine;

namespace UnityTemplateProjects
{
	public class CameraFaderTrigger : MonoBehaviour
	{
		private readonly Collider[] _overlapColliders;

		private readonly Dictionary<ObjectFader, int> _objectFaders;

		[Tooltip("Delay before the end of immunity, if the object is in the camera area")]
		[SerializeField]
		private float _delayBeforFadeCurrent;

		[SerializeField]
		private float _updateInterval;

		[SerializeField]
		private Transform _transform;

		[SerializeField]
		private LayerMask _collisionMask;

		private readonly HashSet<Collider> _currentColliders;

		private float _nextTimeToOverlap;

		private ObjectSelection _objectSelection;

		private NestingLevelManager _levelManager;

		private LevelSwitcher _levelSwitcher;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnLevelSwitch(NestingObject nestingObject, NestingLevelManager.NestingInfo currentNesting)
		{
		}

		private void OnOverlapEnter(Collider other)
		{
		}

		private void OnOverlapExit(Collider other)
		{
		}

		private bool IsImmunity(ObjectFader objectFader)
		{
			return false;
		}

		private void Update()
		{
		}

		private void CheckTriggers()
		{
		}

		private void OnCurrentSelectionChanged(ObjectFocusCamera currentFocusCamera)
		{
		}
	}
}
