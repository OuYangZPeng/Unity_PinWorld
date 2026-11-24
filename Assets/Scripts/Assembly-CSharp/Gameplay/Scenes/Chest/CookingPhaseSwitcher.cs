using System;
using System.Collections.Generic;
using Gameplay.Objects;
using UnityEngine;

namespace Gameplay.Scenes.Chest
{
	[DefaultExecutionOrder(1)]
	public class CookingPhaseSwitcher : MonoBehaviour
	{
		[Serializable]
		public class PhaseInfo
		{
			public GameObject m_phaseContainer;

			public CompoundObjectsEventsHandler m_compoundObjectsEventsHandler;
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
		private PhaseInfo[] _phaseInfos;

		private CookingPhaseController _cookingPhaseController;

		private int _currentPhaseIndex;

		private bool _allPhasesDone;

		private readonly Dictionary<int, int> _clonesDict;

		private void Start()
		{
		}

		private void LoadState(out int currentPhaseIndex)
		{
			currentPhaseIndex = default;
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
