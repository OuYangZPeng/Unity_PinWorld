using System;
using System.Collections.Generic;
using UnityEngine;
using Utilities.ExecutionOrderControl.Attributes;

namespace UI.Diary
{
	[ExecuteBefore(typeof(LocalizeTextMeshProSimpleFormat))]
	public class DiaryAchievePageView1 : MonoBehaviour
	{
		[Serializable]
		public class AchievementItemInfo : AchievePageUtils.BaseAchievementItemInfo
		{
		}

		[SerializeField]
		private AchievementItemInfo _readEveryStory;

		[SerializeField]
		private AchievementItemInfo _placePieces1;

		[SerializeField]
		private AchievementItemInfo _placePieces2;

		[SerializeField]
		private AchievementItemInfo _placePieces3;

		[SerializeField]
		private AchievementItemInfo _firstPhoto;

		[SerializeField]
		private AchievementItemInfo _replayAnyLevel;

		[SerializeField]
		private AchievementItemInfo _unpackIt;

		[SerializeField]
		private AchievementItemInfo _petCharacters;

		[SerializeField]
		private GameObject _petAnimObject;

		private readonly List<AchievementItemInfo> _allItems;

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}
	}
}
