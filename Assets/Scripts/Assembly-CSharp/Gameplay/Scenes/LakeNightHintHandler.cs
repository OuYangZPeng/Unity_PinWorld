using System;
using System.Collections.Generic;
using Gameplay.Objects;
using UnityEngine;

namespace Gameplay.Scenes
{
	public class LakeNightHintHandler : MonoBehaviour
	{
		[Serializable]
		public class LevitationObjectHintInfo
		{
			public LevitationObject m_levitationObject;

			public HintCameraPosInfo m_hintCameraPosInfo;
		}

		[SerializeField]
		private LevitationObjectHintInfo[] _levitationHintInfos;

		[SerializeField]
		private CurveScriptableObject _autorotateTargetCurve;

		private GameCameraController _gameCameraController;

		private HintSystem _hintSystem;

		private ObjectsPanel _objectsPanel;

		private NestingLevelManager _levelManager;

		private readonly HashSet<LevitationObject> _levitationObjectsSet;

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void OnHintStateChanged(HintSystem.State prevState, HintSystem.State newState)
		{
		}
	}
}
