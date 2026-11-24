using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using GameInput;
using Gameplay.Objects;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

namespace UI.HUD
{
	public class VillageStartTutorialView : BaseScreenView
	{
		[CompilerGenerated]
		private sealed class _003CHideCoroutine_003Ed__31 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public VillageStartTutorialView _003C_003E4__this;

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
			public _003CHideCoroutine_003Ed__31(int _003C_003E1__state)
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

		[CompilerGenerated]
		private sealed class _003CShowCoroutine_003Ed__29 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public VillageStartTutorialView _003C_003E4__this;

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
			public _003CShowCoroutine_003Ed__29(int _003C_003E1__state)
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

		private const string CHANNEL_KEY = "VillageStartTutorialView";

		[RequiredField]
		[SerializeField]
		private VideoPlayer _videoPlayer;

		[RequiredField]
		[SerializeField]
		private RawImage _videoImage;

		[RequiredField]
		[SerializeField]
		private CanvasGroup _canvasGroup;

		[SerializeField]
		private float _delayToEnableClose;

		[Header("Show/Hide")]
		[RequiredField]
		[SerializeField]
		private RectTransform _contentScale;

		[SerializeField]
		private float _showDuration;

		[SerializeField]
		private float _hideDuration;

		[SerializeField]
		private AnimationCurve _showScaleCurve;

		[SerializeField]
		private AnimationCurve _hideScaleCurve;

		private GameCameraController _gameCameraController;

		private HintSystem _hintSystem;

		private RenderTexture _rt;

		private bool _activeMapChanged;

		private bool _errorOnPlayVideo;

		private float _timeToAllowClose;

		private Coroutine _showCoroutine;

		private Coroutine _hideCoroutine;

		protected override bool m_autoActivateMenuInput => false;

		public override bool m_autoDisableCamera => false;

		protected override void Awake()
		{
		}

		protected override void OnDestroy()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		public void Show(bool manualOpen)
		{
		}

		public void HideClick()
		{
		}

		private void VideoPlayerOnStarted(VideoPlayer source)
		{
		}

		[IteratorStateMachine(typeof(_003CShowCoroutine_003Ed__29))]
		private IEnumerator ShowCoroutine()
		{
			return null;
		}

		public void HideWithAnim()
		{
		}

		[IteratorStateMachine(typeof(_003CHideCoroutine_003Ed__31))]
		private IEnumerator HideCoroutine()
		{
			return null;
		}

		private void VideoPlayerOnError(VideoPlayer source, string message)
		{
		}

		public override void OnFocus(bool focus, IScreen nextScreen)
		{
		}

		protected override bool CheckBackPressed(InputController inputController)
		{
			return false;
		}

		public override void UpdateBackPressed(InputController inputController)
		{
		}

		public override bool CanTogglePause()
		{
			return false;
		}
	}
}
