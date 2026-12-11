using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using GameInput;
using Gameplay.Scenes;
using UI.Utils;
using UnityEngine;

namespace UI.HUD
{
	public class TakeObjectScreenView : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass85_0
		{
			public bool firstShow;

			public TakeObjectScreenView _003C_003E4__this;

			public int indexInGroup;

			public bool panelSFXPlayed;

#if PINWORLD_ENABLE_FMOD
			public Action<BaseSoundSFX.EventInfo> _003C_003E9__3;
#endif

#if PINWORLD_ENABLE_FMOD
			internal void _003CAnimCoroutine_003Eb__0(BaseSoundSFX.EventInfo eventInfo)
			{
			}
#endif

			internal void _003CAnimCoroutine_003Eb__1(float progress)
			{
			}

			internal void _003CAnimCoroutine_003Eb__2(float progress)
			{
			}

#if PINWORLD_ENABLE_FMOD
			internal void _003CAnimCoroutine_003Eb__3(BaseSoundSFX.EventInfo eventInfo)
			{
			}
#endif

			internal void _003CAnimCoroutine_003Eb__4(float progress)
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass85_1
		{
			public bool objectUnlocked;

			public _003C_003Ec__DisplayClass85_0 CS_0024_003C_003E8__locals1;

			internal void _003CAnimCoroutine_003Eb__5(float progress)
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003CAnimCoroutine_003Ed__85 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public bool firstShow;

			public TakeObjectScreenView _003C_003E4__this;

			public int indexInGroup;

			private _003C_003Ec__DisplayClass85_0 _003C_003E8__1;

			public CollectableObject collectableObject;

			private _003C_003Ec__DisplayClass85_1 _003C_003E8__2;

			private float _003CwaitDuration_003E5__2;

			private float _003Ct_003E5__3;

			private float _003CmaxWaitTS_003E5__4;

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
			public _003CAnimCoroutine_003Ed__85(int _003C_003E1__state)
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
		private sealed class _003CDelayedCheck_003Ed__94 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public TakeObjectScreenView _003C_003E4__this;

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
			public _003CDelayedCheck_003Ed__94(int _003C_003E1__state)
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
		private RectTransform[] _targetRects;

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
		private CollectableObject _testTargetObject;

		[SerializeField]
		private RectTransform _objectContentRect;

		[SerializeField]
		private Transform _currentContainer;

		[SerializeField]
		private bool _smartRotateCorrection;

		[Range(0f, 1f)]
		[SerializeField]
		private float _rotateCorrectionLerp;

		[Tooltip("Коэффициент корректировки угла в зависимости от угла между камерой и оригинальным объектом. Если объект за пределами экрана, то time = 1, и значение должно быть 0")]
		[SerializeField]
		private AnimationCurve _angleCameraCurve;

		[SerializeField]
		private float _maxCurveAngle;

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

		[Min(0f)]
		[SerializeField]
		private float _waitDurationWhenSecondTime;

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

		[SerializeField]
		private AnimationCurve _panelScaleWhileMoveAndHide;

		[Range(0f, 1f)]
		[SerializeField]
		private float _panelScaleSFXTimeWhileMoveAndHide;

		[Header("Move to panel")]
		[Min(0f)]
		[SerializeField]
		private float _moveToPanelDuration;

		[SerializeField]
		private AnimationCurve _moveToPanelPosCurve;

		[SerializeField]
		private AnimationCurve _moveToPanelScaleCurve;

		[SerializeField]
		private AnimationCurve _backAlphaMoveCurve;

		[SerializeField]
		private AnimationCurve _panelScaleWhileMove;

		[Header("Hide Anim")]
		[Min(0f)]
		[SerializeField]
		private float _hideDuration;

		[SerializeField]
		private AnimationCurve _backImageAlphaHideCurve;

		[SerializeField]
		private AnimationCurve _backAlphaHideCurve;

		[SerializeField]
		private AnimationCurve _objectScaleHideCurve;

		[SerializeField]
		private AnimationCurve _panelScaleWhileHide;

		[Range(0f, 1f)]
		[SerializeField]
		private float _panelScaleSFXTimeWhileHide;

		[Range(0f, 1f)]
		[SerializeField]
		private float _unlockIconTimeWhileHide;

		[SerializeField]
		private BaseSoundSFX _showSFX;

		[SerializeField]
		private BaseSoundSFX _panelScaleSFX;

		[SerializeField]
		private BaseSoundSFX _unlockObjectSFX;

		[SerializeField]
		private BaseSoundSFX _putToPanelSFX;

		[SerializeField]
		private VibrationPresetConfig _unlockObjectVibration;

		private ObjectsPanel _objectsPanel;

		private LevelSwitcher _levelSwitcher;

		private NestingLevelManager _nestingLevelManager;

		private GameCameraController _gameCameraController;

		private readonly List<Collider> _colliders;

		private readonly List<CustomLightmapSetter> _customLightmapSetters;

		private readonly List<StoreLightmapData> _storeLightmapDatas;

		private static readonly List<Renderer> OBJECT_RENDERERS;

		private NestingLevelManager.ItemPair _itemPair;

		private Coroutine _coroutine;

		private Coroutine _delayedCheckCoroutine;

		private NestingLevelManager.CurrentNestingGroups _currentElements;

		private readonly List<CollectableObject> _collectedObjects;

		private bool _itemExistsInCurrentGroup;

		private bool _isVisible;

		private bool _skipped;

		private bool _canSkip;

		private Vector2? _startMousePos;

		private Vector2 _prevMousePos;

		private bool _dragging;

		private Quaternion _objectRotation;

		private float _objectRotationScale;

		public bool m_isVisible => false;

		private void Awake()
		{
		}

		private void OnItemAddedToPanel(NestingLevelManager.ItemPair itemPair)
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

		private void UpdateCurrentElements()
		{
		}

		private void OnBeforeLevelSwitch(ObjectPart objectPart, NestingLevelManager.NestingInfo nestingInfo)
		{
		}

		private void OnLevelSwitched(NestingObject nestingObject, NestingLevelManager.NestingInfo nestingInfo)
		{
		}

		public void ShowAndUnlock(CollectableObject collectableObject, bool firstShow)
		{
		}

		public void ShowAndUnlock(CollectableObject collectableObject, int indexInGroup, bool firstShow)
		{
		}

		private void SetVisible(bool visible)
		{
		}

		private void OnCurrentObjectsGroupChanged(NestingLevelManager.ObjectsGroup objectsGroup)
		{
		}

		[IteratorStateMachine(typeof(_003CAnimCoroutine_003Ed__85))]
		private IEnumerator AnimCoroutine(CollectableObject collectableObject, int indexInGroup, bool firstShow)
		{
			return null;
		}

		private void ForceComplete()
		{
		}

		private void Update()
		{
		}

		private void UpdateInput()
		{
		}

		private void AddObject(ObjectPart targetObject)
		{
		}

		private void AddObject(ObjectPart cloneInPanel, ObjectPart targetObject)
		{
		}

		private void SetRotation(NestingLevelManager.ItemPair item)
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

		[IteratorStateMachine(typeof(_003CDelayedCheck_003Ed__94))]
		private IEnumerator DelayedCheck()
		{
			return null;
		}

		private void CheckUnlockedObjects()
		{
		}

		private bool TryUnlockDraggableObject(List<NestingLevelManager.ItemPair> draggableObjects, int i, CollectableObject collectableObject)
		{
			return false;
		}

		private int GetObjectIndexInCurrentGroup(ObjectPart targetObjectPart)
		{
			return 0;
		}
	}
}
