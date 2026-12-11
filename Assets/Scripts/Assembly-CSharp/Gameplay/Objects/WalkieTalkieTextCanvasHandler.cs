using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
#if PINWORLD_ENABLE_LOCALIZATION
using UnityEngine.Localization;
#endif
using UnityEngine.UI;

namespace Gameplay.Objects
{
	public class WalkieTalkieTextCanvasHandler : MonoBehaviour
	{
		[Serializable]
		public class ItemInfo
		{
#if PINWORLD_ENABLE_LOCALIZATION
			public LocalizedString m_text;
#endif

			public Color m_speakerColor;

			public bool m_speakerBold;

			public Color m_imageColor;
		}

		[Serializable]
		private class AnimationInfo
		{
			[Min(0f)]
			public float m_duration;

			public AnimationCurve m_alphaCurve;

			public AnimationCurve m_scaleCurve;

			public AnimationCurve m_posYCurve;

			public float m_startYOffset;

			public float m_endYOffset;
		}

		private enum AnimationRequestType
		{
			Show = 0,
			Hide = 1
		}

		private struct AnimationRequest
		{
			public readonly AnimationRequestType m_type;

			public readonly int m_index;

			public AnimationRequest(AnimationRequestType type, int index)
			{
				m_type = AnimationRequestType.Show;
				m_index = 0;
			}
		}

		[CompilerGenerated]
		private sealed class _003CAnimate_003Ed__40 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public AnimationInfo animationInfo;

			public WalkieTalkieTextCanvasHandler _003C_003E4__this;

			private float _003Ctime_003E5__2;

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
			public _003CAnimate_003Ed__40(int _003C_003E1__state)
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
		private sealed class _003CHideDelayProcess_003Ed__38 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public WalkieTalkieTextCanvasHandler _003C_003E4__this;

			private float _003Ctime_003E5__2;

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
			public _003CHideDelayProcess_003Ed__38(int _003C_003E1__state)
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
		private sealed class _003CHideProcess_003Ed__37 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public WalkieTalkieTextCanvasHandler _003C_003E4__this;

			public int index;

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
			public _003CHideProcess_003Ed__37(int _003C_003E1__state)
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
		private sealed class _003CProcessAnimationQueue_003Ed__35 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public WalkieTalkieTextCanvasHandler _003C_003E4__this;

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
			public _003CProcessAnimationQueue_003Ed__35(int _003C_003E1__state)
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
		private sealed class _003CShowProcess_003Ed__36 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public WalkieTalkieTextCanvasHandler _003C_003E4__this;

			public int index;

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
			public _003CShowProcess_003Ed__36(int _003C_003E1__state)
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
		private WalkieTalkieSFXPlayer _walkieTalkieSFXPlayer;

		[SerializeField]
		private ItemInfo[] _items;

		[SerializeField]
		private RectTransform _contentTransform;

		[SerializeField]
		private Canvas _canvas;

		[SerializeField]
		private CanvasGroup _canvasGroup;

		[SerializeField]
		private Image _image;

		[SerializeField]
		private LocalizeTextMeshProFormat _localizeTextMeshPro;

		[SerializeField]
		private float _distanceScaleMultiplier;

		[SerializeField]
		private float _minDistanceScale;

		[SerializeField]
		private float _maxDistanceScale;

		[SerializeField]
		private AnimationInfo _showAnimation;

		[SerializeField]
		[Min(0f)]
		private float _hideDelay;

		[SerializeField]
		private AnimationInfo _hideAnimation;

		private readonly Queue<AnimationRequest> _animationQueue;

		private Coroutine _animationCoroutine;

		private Vector3 _baseLocalPosition;

		private Vector3 _baseLocalScale;

		private float _animationScale;

		private Transform _cameraTransform;

		private string _rawText;

		private string _styledText;

		private int _visibleIndex;

		private bool _initialized;

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void OnDestroy()
		{
		}

		private void Update()
		{
		}

		private void OnSFXPlay(int index)
		{
		}

		private void OnSFXStop(int index)
		{
		}

		private void StartAnimationQueue()
		{
		}

		[IteratorStateMachine(typeof(_003CProcessAnimationQueue_003Ed__35))]
		private IEnumerator ProcessAnimationQueue()
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CShowProcess_003Ed__36))]
		private IEnumerator ShowProcess(int index)
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CHideProcess_003Ed__37))]
		private IEnumerator HideProcess(int index)
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CHideDelayProcess_003Ed__38))]
		private IEnumerator HideDelayProcess()
		{
			return null;
		}

		private bool HasQueuedShowRequest()
		{
			return false;
		}

		[IteratorStateMachine(typeof(_003CAnimate_003Ed__40))]
		private IEnumerator Animate(AnimationInfo animationInfo)
		{
			return null;
		}

		private void ApplyAnimationState(AnimationInfo animationInfo, float progress)
		{
		}

		private static float Evaluate(AnimationCurve curve, float progress)
		{
			return 0f;
		}

		private void ApplySpeakerTags(ItemInfo item)
		{
		}

		private void StopAnimationImmediate()
		{
		}

		private void SetHiddenImmediate()
		{
		}

		private void SetCanvasEnabled(bool value)
		{
		}

		private void UpdateContentScaleByCameraDistance()
		{
		}

		private float GetContentScaleByDistance(float distance)
		{
			return 0f;
		}

		private Transform GetCameraTransform()
		{
			return null;
		}

		private void InitBaseTransform()
		{
		}

		private bool IsValidTextIndex(int index)
		{
			return false;
		}

		private void Unsubscribe()
		{
		}
	}
}
