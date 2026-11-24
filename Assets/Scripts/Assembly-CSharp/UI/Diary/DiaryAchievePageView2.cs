using System;
using System.Collections.Generic;
using UnityEngine;
using Utilities.ExecutionOrderControl.Attributes;

namespace UI.Diary
{
	[ExecuteBefore(typeof(LocalizeTextMeshProSimpleFormat))]
	public class DiaryAchievePageView2 : MonoBehaviour
	{
		[Serializable]
		public class AchievementItemInfo : AchievePageUtils.BaseAchievementItemInfo
		{
		}

		[SerializeField]
		private AchievementItemInfo _lightItUp;

		[SerializeField]
		private AchievementItemInfo _walkieTalkie;

		[SerializeField]
		private AchievementItemInfo _findMonks;

		[SerializeField]
		private AchievementItemInfo _handOnDeck;

		[SerializeField]
		private AchievementItemInfo _photoStraw;

		[SerializeField]
		private AchievementItemInfo _photoBee;

		[SerializeField]
		private AchievementItemInfo _photoFireplace;

		[SerializeField]
		private AchievementItemInfo _photoCaptain;

		private readonly List<AchievementItemInfo> _allItems;

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}
	}
}
