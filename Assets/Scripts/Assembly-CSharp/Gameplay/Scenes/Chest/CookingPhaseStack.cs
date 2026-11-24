using System;
using System.Collections.Generic;
using Gameplay.Objects;
using UnityEngine;

namespace Gameplay.Scenes.Chest
{
	[DefaultExecutionOrder(1)]
	public class CookingPhaseStack : MonoBehaviour
	{
		[Serializable]
		public class PhaseInfo
		{
			public GameObject m_object;

			public ObjectPart m_objectPart;
		}

		[Min(0f)]
		[SerializeField]
		private int _beatOffset;

		[Min(1f)]
		[SerializeField]
		private int _beatSlicing;

		[SerializeField]
		private bool _playAllAfterCompleteAll;

		[SerializeField]
		private AutomaticObjectsPlacer[] _waitAutoPlacersForSwitchPhase;

		[SerializeField]
		private CompoundObjectsEventsHandler _waitObjectsForRestartAll;

		[SerializeField]
		private bool _hidePlacedObjects;

		[SerializeField]
		private PhaseInfo[] _phaseInfos;

		private CookingPhaseController _cookingPhaseController;

		private int _currentPhaseIndex;

		private bool _allPhasesDone;

		private readonly Dictionary<int, int> _clonesDict;

		private void Start()
		{
		}

		private void LoadState()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void OnPhaseTick(int beatIndex)
		{
		}

		private bool IsAutoPlacing()
		{
			return false;
		}

		private int GetNextPhaseIndex()
		{
			return 0;
		}

		private void SwitchToPhase(int nextIndex)
		{
		}
	}
}
