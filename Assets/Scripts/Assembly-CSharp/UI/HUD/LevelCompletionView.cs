using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Systems;
using Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace UI.HUD
{
	public class LevelCompletionView : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CHideWithFadeCoroutine_003Ed__33 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public LevelCompletionView _003C_003E4__this;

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
			public _003CHideWithFadeCoroutine_003Ed__33(int _003C_003E1__state)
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
		private Image _backImage;

		[SerializeField]
		private Image _fillImage;

		[SerializeField]
		private RectTransform _indicatorTransform;

		[Range(0f, 59.99f)]
		[SerializeField]
		private float _lerpFactor;

		[SerializeField]
		private float _hideDuration;

		[SerializeField]
		private AnimationCurve _hideFadeCurve;

		[SerializeField]
		private CanvasGroup _canvasGroup;

		private LevelSwitcher _levelSwitcher;

		private NestingLevelManager _levelManager;

		private LevelCompleteHandler _levelCompleteHandler;

		private LevelProgressController _levelProgressController;

		private LevelCompletionHandler _levelCompletionHandler;

		public readonly Message<float> m_onFillProgressChanged;

		private float _currentProgress;

		private float _targetProgress;

		private RectTransform _indicatorParent;

		private bool _needHide;

		private Coroutine _fadeCoroutine;

		private Cheats _cheats;

		private int _totalCount;

		private int _nonPlacedCount;

		private int _activateFrame;

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void Start()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnCurrentProgressChanged(float progress)
		{
		}

		private void OnLevelSwitched(NestingObject nestingObject, NestingLevelManager.NestingInfo nestingInfo)
		{
		}

		private void OnTotalLevelCompleted()
		{
		}

		private void SetFillProgress(float fillProgress)
		{
		}

		private void Update()
		{
		}

		public void HideWithFade(bool immediate)
		{
		}

		[IteratorStateMachine(typeof(_003CHideWithFadeCoroutine_003Ed__33))]
		private IEnumerator HideWithFadeCoroutine()
		{
			return null;
		}

		private void OnDeactivateUIChanged(bool deactivateUI)
		{
		}
	}
}
