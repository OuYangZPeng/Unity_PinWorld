using System;
using System.Collections.Generic;
using Gameplay.Objects;
using UnityEngine;

namespace Gameplay.Scenes.Chest
{
	[DefaultExecutionOrder(1)]
	public class CookingPhase13 : MonoBehaviour
	{
		[Serializable]
		public class ObjectPhaseInfo
		{
			public ObjectPart m_state0;

			public ObjectPart m_state1;

			public ObjectPart m_state2;

			private ObjectPart[] _states;

			public ObjectPart[] m_states => null;
		}

		[Min(0f)]
		[SerializeField]
		private int _beatOffset;

		[Min(1f)]
		[SerializeField]
		private int _beatSlicing;

		[SerializeField]
		private AutomaticObjectsPlacer[] _waitAutoPlacersForSwitchPhase;

		[SerializeField]
		private CompoundObjectsEventsHandler _waitObjectsForRestartAll;

		[SerializeField]
		private ObjectPhaseInfo[] _objectPhaseInfos;

		private CookingPhaseController _cookingPhaseController;

		private int _currentPhaseIndex;

		private int _currentSubPhaseIndex;

		private readonly Dictionary<int, int> _clonesDict;

		private bool _allCompleted;

		private void Start()
		{
		}

		private void LoadState(out int currentPhase, out bool allCompleted)
		{
			currentPhase = default;
			allCompleted = default;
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

		private void GetNextPhaseIndex(out int phaseIndex, out int subPhaseIndex)
		{
			phaseIndex = default;
			subPhaseIndex = default;
		}

		private void SwitchToPhase(int nextIndex, int nextSubPhaseIndex)
		{
		}

		private int GetPhase1IndexByObjectIndex(int index)
		{
			return 0;
		}
	}
}
