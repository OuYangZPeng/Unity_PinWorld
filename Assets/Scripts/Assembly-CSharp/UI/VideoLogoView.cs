using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
#if PINWORLD_ENABLE_FMOD
using FMOD.Studio;
#endif
#if PINWORLD_ENABLE_FMOD
using EventInstance = FMOD.Studio.EventInstance;
#endif
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

namespace UI
{
	public class VideoLogoView : BaseLogoView
	{
		[CompilerGenerated]
		private sealed class _003CShowFallbackCoroutine_003Ed__28 : IEnumerable<object>, IEnumerable, IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			private int _003C_003El__initialThreadId;

			public VideoLogoView _003C_003E4__this;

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
			public _003CShowFallbackCoroutine_003Ed__28(int _003C_003E1__state)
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

			[DebuggerHidden]
			IEnumerator<object> IEnumerable<object>.GetEnumerator()
			{
				return null;
			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return null;
			}
		}

		[CompilerGenerated]
		private sealed class _003CShowProcess_003Ed__27 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public VideoLogoView _003C_003E4__this;

			private float _003CmaxWaitVideoTime_003E5__2;

#if PINWORLD_ENABLE_FMOD
			private EventDescription _003CeventDesc_003E5__3;
#endif

			private float _003Ct_003E5__4;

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
			public _003CShowProcess_003Ed__27(int _003C_003E1__state)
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

		[RequiredField]
		[SerializeField]
		private VideoPlayer _videoPlayer;

		[RequiredField]
		[SerializeField]
		private RawImage _videoImage;

		[RequiredField]
		[SerializeField]
		private CanvasGroup _canvasGroup;

		[RequiredField]
		[SerializeField]
		private BaseSoundSFX _logoSFX;

		[Header("Show/Hide")]
		[SerializeField]
		private float _showDuration;

		[SerializeField]
		private float _hideDuration;

		[SerializeField]
		private AnimationCurve _showCurve;

		[SerializeField]
		private AnimationCurve _hideCurve;

		[Header("Fallback")]
		[RequiredField]
		[SerializeField]
		private Image _fallbackImage;

		[SerializeField]
		private float _showFallbackDuration;

		[SerializeField]
		private float _visibleFallbackDuration;

		[SerializeField]
		private AnimationCurve _showFallbackCurve;

		private RenderTexture _rt;

		private bool _videoPrepared;

		private bool _videoStarted;

		private bool _errorOnPlayVideo;

#if PINWORLD_ENABLE_FMOD
		private BaseSoundSFX.EventInfo _eventInfo;
#endif

#if PINWORLD_ENABLE_FMOD
		private EventInstance _eventInstance;
#endif

		private bool _sfxLoadStateOk;

		public override CanvasGroup m_canvasGroup => null;

		private void Awake()
		{
		}

		private void OnDisable()
		{
		}

		private void OnDestroy()
		{
		}

		private void VideoPlayerOnPrepared(VideoPlayer source)
		{
		}

		private void VideoPlayerOnStarted(VideoPlayer source)
		{
		}

		private void VideoPlayerOnError(VideoPlayer source, string message)
		{
		}

		[IteratorStateMachine(typeof(_003CShowProcess_003Ed__27))]
		public override IEnumerator ShowProcess()
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CShowFallbackCoroutine_003Ed__28))]
		private IEnumerable ShowFallbackCoroutine()
		{
			return null;
		}

		private void Play()
		{
		}
	}
}
