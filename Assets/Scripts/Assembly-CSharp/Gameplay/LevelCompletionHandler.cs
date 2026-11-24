using System.Collections.Generic;
using Subtitles;
using UnityEngine;

namespace Gameplay
{
	public class LevelCompletionHandler : MonoBehaviour
	{
		public class AutoClonesInfo
		{
			public bool m_hasNonPlaced;

			public bool m_hasManualClone;

			public readonly HashSet<ObjectPart> m_objectParts;
		}

		private LevelSwitcher _levelSwitcher;

		private SubtitlesController _subtitlesController;

		private NestingLevelManager _levelManager;

		private LevelCompleteHandler _levelCompleteHandler;

		private LevelProgressController _levelProgressController;

		public readonly Message<float> m_onCurrentProgressChanged;

		public readonly Message<bool> m_isMainNestingChanged;

		public readonly Dictionary<int, AutoClonesInfo> m_autoClonesInfos;

		public readonly Dictionary<int, AutoClonesInfo> m_manualClonesInfos;

		public readonly HashSet<ObjectPart> m_nonCloneObjects;

		private float _currentProgress;

		private bool _isInMainNesting;

		private int _totalCount;

		private int _nonPlacedCount;

		public float m_currentProgress
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public bool m_isInMainNesting
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		private void Awake()
		{
		}

		private void Start()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnPlacedObjectPart(NestingLevelManager.NestingObjectParts nestingObjectParts, ObjectPart objectPart)
		{
		}

		private void OnLevelSwitched(NestingObject nestingObject, NestingLevelManager.NestingInfo nestingInfo)
		{
		}

		private void CalcObjectsCount()
		{
		}

		private void OnTotalLevelCompleted()
		{
		}

		private float CalcCurrentProgress()
		{
			return 0f;
		}

		private int GetNonPlacedCount()
		{
			return 0;
		}
	}
}
