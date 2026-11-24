using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace UI.HUD
{
	[RequireComponent(typeof(CanvasGroup))]
	public class ScrollUIView : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CFadeAnim_003Ed__12 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public ScrollUIView _003C_003E4__this;

			public bool visibleByPause;

			public bool visibleByGameplay;

			private float _003CtargetAlpha_003E5__2;

			private float _003Cspeed_003E5__3;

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
			public _003CFadeAnim_003Ed__12(int _003C_003E1__state)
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

		[Min(0.001f)]
		[SerializeField]
		private float _fadeDuration;

		private CanvasGroup _canvasGroup;

		private Canvas _canvas;

		private ObjectsPanel _objectsPanel;

		private LevelSwitcher _levelSwitcher;

		private void Awake()
		{
		}

		private void Start()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnVisibleByGameplayChanged(bool visibleByGameplay)
		{
		}

		private void OnVisibleByPauseChanged(bool visibleByPause)
		{
		}

		private void OnLevelSwitched(NestingObject nestingObject, NestingLevelManager.NestingInfo nestingInfo)
		{
		}

		private void UpdateVisible()
		{
		}

		[IteratorStateMachine(typeof(_003CFadeAnim_003Ed__12))]
		private IEnumerator FadeAnim(bool visibleByGameplay, bool visibleByPause)
		{
			return null;
		}

		private void FadeImmediately(bool visibleByGameplay, bool visibleByPause)
		{
		}
	}
}
