using System;
using UnityEngine;
using Utilities.ExecutionOrderControl.Attributes;

namespace UI.Diary
{
	[ExecuteBefore(typeof(LocalizeTextMeshProSimpleFormat))]
	public class DiaryAchievePageView0 : MonoBehaviour
	{
		[Serializable]
		public class AchievementItemInfo : AchievePageUtils.BaseAchievementItemInfo
		{
		}

		[SerializeField]
		private AchievementItemInfo[] _items;

		private void OnEnable()
		{
		}
	}
}
