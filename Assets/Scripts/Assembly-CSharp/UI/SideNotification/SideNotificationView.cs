using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UI.Diary;
using UnityEngine;
using UnityEngine.UI;

namespace UI.SideNotification
{
	public class SideNotificationView : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CShowProcess_003Ed__24 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public SideNotificationView _003C_003E4__this;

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
			public _003CShowProcess_003Ed__24(int _003C_003E1__state)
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
		private DiaryView _diaryView;

		[SerializeField]
		private CanvasGroup _canvasGroup;

		[SerializeField]
		private Image _image;

		[SerializeField]
		private RectTransform _rectRoot;

		[SerializeField]
		private RectTransform _contentRoot;

		private ProgressManager _progressManager;

		private bool _showed;

		private Coroutine _showCoroutine;

		private int _lorPageIndex;

		private bool _pressed;

		private bool _handlingButtonPressed;

		public bool m_handlingButtonPressed => false;

		private void Awake()
		{
		}

		public void ShowNewLor(UnityEngine.Sprite sprite, int lorPage)
		{
		}

		private void ForceHide()
		{
		}

		private void SetPos(float lerpPos)
		{
		}

		[IteratorStateMachine(typeof(_003CShowProcess_003Ed__24))]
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
