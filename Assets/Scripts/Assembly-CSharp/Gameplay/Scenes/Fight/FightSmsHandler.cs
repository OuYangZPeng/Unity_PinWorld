using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Gameplay.Scenes.Fight
{
	public class FightSmsHandler : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CShowCoroutine_003Ed__17 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public CanvasGroup canvasGroup;

			public FightSmsHandler _003C_003E4__this;

			public RectTransform container;

			public BaseSoundSFX sfx;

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
			public _003CShowCoroutine_003Ed__17(int _003C_003E1__state)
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
		private RectTransform _benSMSContainer;

		[SerializeField]
		private RectTransform _foxySMSContainer;

		[SerializeField]
		private CanvasGroup _foxySmsCanvasGroup;

		[SerializeField]
		private CanvasGroup _benSmsCanvasGroup;

		[SerializeField]
		private float _showDuration;

		[SerializeField]
		private float _positionOffset;

		[SerializeField]
		private AnimationCurve _showScaleCurve;

		[SerializeField]
		private AnimationCurve _showPosCurve;

		[SerializeField]
		private AnimationCurve _showAlphaCurve;

		[SerializeField]
		private Canvas _canvas;

		[SerializeField]
		private BaseSoundSFX _benSmsSFX;

		[SerializeField]
		private BaseSoundSFX _foxySmsSFX;

		private int _placedObjectCount;

		private bool _initialized;

		private void Awake()
		{
		}

		private void Init()
		{
		}

		public void AnyObjectPlaced(bool immediate)
		{
		}

		[IteratorStateMachine(typeof(_003CShowCoroutine_003Ed__17))]
		private IEnumerator ShowCoroutine(RectTransform container, CanvasGroup canvasGroup, BaseSoundSFX sfx)
		{
			return null;
		}
	}
}
