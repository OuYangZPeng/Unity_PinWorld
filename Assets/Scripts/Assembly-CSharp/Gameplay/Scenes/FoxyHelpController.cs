using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UI.HUD;
using UnityCommon;
using UnityEngine;

namespace Gameplay.Scenes
{
	public class FoxyHelpController : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass47_0
		{
			public Transform t;

			public Vector3 objectScale;

			public FoxyHelpController _003C_003E4__this;

			public Vector3 startLocalPos;

			public Vector3 targetLocalPos;

			public AnimationCurve posCurve;

			public float curveDuration;

			public Vector3 startPos;

			public Vector3 targetPos;

			public Quaternion startRotation;

			public Quaternion targetRotation;

			public Vector3 startScale;

			public Vector3 targetScale;

			internal void _003CHelpAnimProcess_003Eb__0(float progress)
			{
			}

			internal void _003CHelpAnimProcess_003Eb__1(float progress)
			{
			}

			internal void _003CHelpAnimProcess_003Eb__2(float progress)
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003CHelpAnimProcess_003Ed__47 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public FoxyHelpController _003C_003E4__this;

			public List<NestingLevelManager.ItemPair> panelObjects;

			public int itemPairIndex;

			public int targetIndex;

			private _003C_003Ec__DisplayClass47_0 _003C_003E8__1;

			private NestingLevelManager.ItemPair.TargetInfo _003CitemTarget_003E5__2;

			private IDraggableCloneObject _003CprevCloneInPanel_003E5__3;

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
			public _003CHelpAnimProcess_003Ed__47(int _003C_003E1__state)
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
		private bool _helpEnabled;

		[Tooltip("Прямоугольник экрана в котором будет производиться поиск объекта")]
		[SerializeField]
		private Rect _searchViewportRect;

		[SerializeField]
		private RectTransform _foxyCursorTransform;

		[SerializeField]
		private int _firstHelpCount;

		[SerializeField]
		private UnityEngine.Vector2Int _firstHelpIntervalRandom;

		[SerializeField]
		private UnityEngine.Vector2Int _helpIntervalRandom;

		[SerializeField]
		private BaseSoundSFX _placeByFoxyStartSFX;

		[SerializeField]
		private BaseSoundSFX _placeByFoxyEndSFX;

		[SerializeField]
		private List<ObjectPart> _ignoreToPlaceByFoxy;

		private readonly HashSet<ObjectPart> _ignoreToPlaceByFoxySet;

		[Header("Show")]
		[SerializeField]
		private float _showObjectDuration;

		[SerializeField]
		private AnimationCurve _showCursorScaleCurve;

		[SerializeField]
		private AnimationCurve _showObjectScaleCurve;

		[Header("Drag")]
		[SerializeField]
		private float _dragObjectDuration;

		[SerializeField]
		private AnimationCurve _dragObjectPositionCurve;

		[SerializeField]
		private List<AnimationCurve> _dragObjectPositionCurves;

		[SerializeField]
		private AnimationCurve _dragObjectScaleMultiplierCurve;

		[Header("Hide")]
		[SerializeField]
		private float _hideCursorDuration;

		[SerializeField]
		private AnimationCurve _hideCursorScaleCurve;

		public readonly Message<bool> m_helpEnabledChanged;

		public readonly Message m_onHelpStarted;

		public readonly Message m_onHelpCompleted;

		private ObjectsPanel _objectsPanel;

		private LevelSwitcher _levelSwitcher;

		private NestingLevelManager _nestingLevelManager;

		private ObjectPartPlaceHandler _objectPartPlaceHandler;

		private GameCameraController _gameCameraController;

		private TakeObjectScreenView _takeObjectScreenView;

		private ObjectSelection _objectSelection;

		private LevelProgressController _levelProgressController;

		private readonly ManualCoroutineRunner _coroutineRunner;

		private ManualCoroutine _coroutine;

		private Camera _camera;

		private int _disableInFrame;

		private NestingLevelManager.ItemPair _itemPair;

		private int _itemPairIndex;

		private int _targetIndex;

		private int _placedObjectCount;

		private int _randomPlaceIntervalValue;

		private int _placedByHintObjectCount;

		private bool _placeByHelp;

		public bool m_helpEnabled => false;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnLateObjectPlaced(NestingLevelManager.ItemPair itemPair, ObjectPart objectPart)
		{
		}

		private void OnBeforeLevelSwitch(ObjectPart objectPart, NestingLevelManager.NestingInfo nestingInfo)
		{
		}

		[IteratorStateMachine(typeof(_003CHelpAnimProcess_003Ed__47))]
		private IEnumerator HelpAnimProcess(List<NestingLevelManager.ItemPair> panelObjects, int itemPairIndex, int targetIndex)
		{
			return null;
		}

		private Vector3 GetCanvasPosition(Vector3 worldPos)
		{
			return default;
		}

		private void FitObjectToCell(NestingLevelManager.ItemPair itemPair, out Vector3 targetLocalPos)
		{
			targetLocalPos = default;
		}

		private int GetItemPairIndexOnScreen(List<NestingLevelManager.ItemPair> panelObjects, Vector3 targetPos, out int targetIndex)
		{
			targetIndex = default;
			return 0;
		}

		private float GetScreenSizeFromBounds(Bounds bounds)
		{
			return 0f;
		}

		private void HelpComplete()
		{
		}

		private void Update()
		{
		}

		private bool Run(ObjectPart lastPlacedObject)
		{
			return false;
		}

		public void SetHelpEnabled(bool value)
		{
		}
	}
}
