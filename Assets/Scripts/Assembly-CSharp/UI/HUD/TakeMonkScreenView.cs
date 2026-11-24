using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Gameplay.Scenes;
using UI.Utils;
using UnityEngine;

namespace UI.HUD
{
	public class TakeMonkScreenView : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass56_0
		{
			public TakeMonkScreenView _003C_003E4__this;

			public bool panelSFXPlayed;

			internal void _003CAnimCoroutine_003Eb__1(float progress)
			{
			}

			internal void _003CAnimCoroutine_003Eb__2(float progress)
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003CAnimCoroutine_003Ed__56 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public TakeMonkScreenView _003C_003E4__this;

			private _003C_003Ec__DisplayClass56_0 _003C_003E8__1;

			private float _003CwaitDuration_003E5__2;

			private float _003Ct_003E5__3;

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
			public _003CAnimCoroutine_003Ed__56(int _003C_003E1__state)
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
		private Camera _camera;

		[SerializeField]
		private Canvas _blockCanvas;

		[SerializeField]
		private CanvasGroup _backCanvasGroup;

		[SerializeField]
		private CanvasGroup _backImageCanvasGroup;

		[SerializeField]
		private RectTransform _startRect;

		[SerializeField]
		private RectTransform _targetRect;

		[SerializeField]
		private LerpBetweenRectTransforms _rectLerp;

		[SerializeField]
		private float _objectRotationSpeedMouse;

		[SerializeField]
		private float _objectRotationSpeedStick;

		[SerializeField]
		private GameObject _glowObject;

		[Tooltip("Для тестов. Используется для копирования поворота")]
		[SerializeField]
		private CollectableMonk _testTargetObject;

		[SerializeField]
		private RectTransform _objectContentRect;

		[SerializeField]
		private Transform _currentContainer;

		[Header("Show Anim")]
		[Min(0f)]
		[SerializeField]
		private float _showDuration;

		[SerializeField]
		private AnimationCurve _backAlphaShowCurve;

		[SerializeField]
		private AnimationCurve _backImageAlphaShowCurve;

		[SerializeField]
		private AnimationCurve _objectScaleShowCurve;

		[Min(0f)]
		[SerializeField]
		private float _waitDurationWhenTaken;

		[Header("Move to panel and hide(no unlock)")]
		[Min(0f)]
		[SerializeField]
		private float _moveToPanelAndHideDuration;

		[SerializeField]
		private AnimationCurve _moveToPanelAndHidePosCurve;

		[SerializeField]
		private AnimationCurve _moveToPanelAndHideScaleCurve;

		[SerializeField]
		private AnimationCurve _backImageAlphaMoveAndHideCurve;

		[SerializeField]
		private AnimationCurve _backAlphaMoveAndHideCurve;

		[Range(0f, 1f)]
		[SerializeField]
		private float _panelScaleSFXTimeWhileMoveAndHide;

		[SerializeField]
		private BaseSoundSFX _showSFX;

		[SerializeField]
		private BaseSoundSFX _panelScaleSFX;

		[SerializeField]
		private BaseSoundSFX _putToPanelSFX;

		private LevelSwitcher _levelSwitcher;

		private GameCameraController _gameCameraController;

		public readonly Message<CollectableMonk> m_onShow;

		public readonly Message<CollectableMonk> m_onHide;

		private readonly List<Collider> _colliders;

		private readonly List<CustomLightmapSetter> _customLightmapSetters;

		private readonly List<StoreLightmapData> _storeLightmapDatas;

		private Coroutine _coroutine;

		private bool _isVisible;

		private bool _skipped;

		private bool _canSkip;

		private Vector2? _startMousePos;

		private Vector2 _prevMousePos;

		private bool _dragging;

		private Quaternion _objectRotation;

		private Quaternion _initialRotation;

		private CollectableMonk _currentCollectable;

		private Transform _visualContainer;

		private Vector3 _containerLocalScale;

		public bool m_isVisible => false;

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

		public void Skip()
		{
		}

		private void OnBeforeLevelSwitch(ObjectPart objectPart, NestingLevelManager.NestingInfo nestingInfo)
		{
		}

		public void ShowAndUnlock(CollectableMonk collectableMonk)
		{
		}

		private void SetVisible(bool visible)
		{
		}

		[IteratorStateMachine(typeof(_003CAnimCoroutine_003Ed__56))]
		private IEnumerator AnimCoroutine()
		{
			return null;
		}

		private void ForceComplete()
		{
		}

		private void LateUpdate()
		{
		}

		private void UpdateInput()
		{
		}

		private void AddObject(Transform visual)
		{
		}

		private void GetItemLocalPosAndScale(out Vector3 localPos, out float scale)
		{
			localPos = default;
			scale = default;
		}

		private void FitObjectToRect(out Vector3 localPos, out float scale)
		{
			localPos = default;
			scale = default;
		}
	}
}
