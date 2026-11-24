using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace UI.SideNotification
{
	public class AchievementNotificationView : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CShowProcess_003Ed__21 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public AchievementNotificationView _003C_003E4__this;

			private float _003Ct_003E5__2;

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
			public _003CShowProcess_003Ed__21(int _003C_003E1__state)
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
		private float _showDuration;

		[SerializeField]
		private AnimationCurve _showPosCurve;

		[SerializeField]
		private BaseSoundSFX _showSFX;

		[SerializeField]
		private float _hideDuration;

		[SerializeField]
		private AnimationCurve _hidePosCurve;

		[SerializeField]
		private BaseSoundSFX _hideSFX;

		[SerializeField]
		private float _visibleDuration;

		[SerializeField]
		private CanvasGroup _canvasGroup;

		[SerializeField]
		private Image _image;

		[SerializeField]
		private RectTransform _contentRoot;

		[SerializeField]
		private LocalizeTextMeshProSimpleFormat _title;

		[SerializeField]
		private LocalizeTextMeshProSimpleFormat _description;

		private bool _showed;

		private Coroutine _showCoroutine;

		private bool _pressed;

		public bool m_showed => false;

		private void Awake()
		{
		}

		public void Show(AchievementNotificationController.AchievementInfo achievementInfo)
		{
		}

		private void ForceHide()
		{
		}

		private void SetPos(float lerpPos)
		{
		}

		[IteratorStateMachine(typeof(_003CShowProcess_003Ed__21))]
		private IEnumerator ShowProcess()
		{
			return null;
		}

		private bool CheckOpenPressed()
		{
			return false;
		}

		public void OnOpenPressed()
		{
		}
	}
}
