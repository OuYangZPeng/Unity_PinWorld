#if PINWORLD_ENABLE_FEEDBACK_SDK
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using AeLa.EasyFeedback;
using GameInput;
using UI;
using UnityEngine;

namespace BugReport
{
	public class BugReportController : MonoBehaviour, IScreen
	{
		[CompilerGenerated]
		private sealed class _003CDelayedAutoSend_003Ed__19 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public int skipFrames;

			public BugReportController _003C_003E4__this;

			private int _003Ci_003E5__2;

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
			public _003CDelayedAutoSend_003Ed__19(int _003C_003E1__state)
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
		private FeedbackForm _feedbackForm;

		[SerializeField]
		private GameObject[] _activeObjects;

		[SerializeField]
		private DebugLogCollector _debugLogCollector;

		[SerializeField]
		private CategoryAuto _categoryAuto;

		[SerializeField]
		private ReportGameState _reportGameState;

		[Header("Auto Send")]
		[SerializeField]
		private bool _autosendOnException;

		[SerializeField]
		private int _skipFramesBeforeAutosend;

		[SerializeField]
		private int _reduceScreenshotSizeBy;

		public readonly Message<FeedbackForm, ReportGameState> m_onCollectData;

		private ActiveScreenController _activeScreenController;

		private bool _disabledAutoSend;

		private int _storedMaxScreenshotWidth;

		private int _storedMaxScreenshotHeight;

		public bool m_autoDisableCamera => false;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnExceptionHandle()
		{
		}

		public void ForceSend(int delayFrames = 1)
		{
		}

		[IteratorStateMachine(typeof(_003CDelayedAutoSend_003Ed__19))]
		private IEnumerator DelayedAutoSend(int skipFrames)
		{
			return null;
		}

		private void SetActiveObjectsVisible(bool active)
		{
		}

		private void Update()
		{
		}

		public void Show()
		{
		}

		private void FormOpened()
		{
		}

		private void FormClosed()
		{
		}

		private void FormSubmitted()
		{
		}

		private void SubmissionFailed()
		{
		}

		private void SubmissionSucceeded()
		{
		}

		public void OnFocus(bool focus, IScreen nextScreen)
		{
		}

		public void OnUpdate(InputController inputController)
		{
		}

		public void UpdateBackPressed(InputController inputController)
		{
		}

		public bool CanTogglePause()
		{
			return false;
		}
	}
}
#endif
