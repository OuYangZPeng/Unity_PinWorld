using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UI.Diary;
using UI.Map;
using UnityEngine;

namespace UI.SideNotification
{
	public class SideNotificationController : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CDelayedShowNotification_003Ed__16 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public SideNotificationController _003C_003E4__this;

			public int lorPageIndex;

			public UnityEngine.Sprite sprite;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CDelayedShowNotification_003Ed__16(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		[SerializeField]
		private DiaryView _diaryView;

		[SerializeField]
		private float _delayBeforeShowNotification;

		[SerializeField]
		private SideNotificationView _sideNotificationView;

		[SerializeField]
		private FadeImage _enterFadeImage;

		[SerializeField]
		private MapView _mapView;

		private ActiveScreenController _activeScreenController;

		private ProgressManager _progressManager;

		private AchievementNotificationController _achievementNotificationController;

		public const string NotificationLastShowedLorPageIndex = "Notification.LastShowedLorPageIndex";

		private Coroutine _showNotificationCoroutine;

		private float _timeToShow;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnDiaryInitialized()
		{
		}

		private void OnLastVisitedLorPageIndexChanged(int pageIndex)
		{
		}

		private void TryToShow()
		{
		}

		[IteratorStateMachine(typeof(_003CDelayedShowNotification_003Ed__16))]
		private IEnumerator DelayedShowNotification(UnityEngine.Sprite sprite, int lorPageIndex)
		{
			return null;
		}
	}
}
