using UI.Diary;
using UnityEngine;
using UnityEngine.UI;

namespace UI.HUD
{
	public class DiaryLorIconNotificationView : MonoBehaviour
	{
		[SerializeField]
		private Image _notificationIcon;

		[SerializeField]
		private DiaryView _diaryView;

		[SerializeField]
		private Animator _animator;

		private static readonly int ANIM_ENABLED;

		private bool _animEnabled;

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void OnDiaryInitialized()
		{
		}

		private void OnLastVisitedLorPageIndexChanged(int pageIndex)
		{
		}

		private void UpdateIconVisible()
		{
		}

		public void SetAnimationEnabled(bool animEnabled)
		{
		}

		private void UpdateAnimEnabled()
		{
		}
	}
}
