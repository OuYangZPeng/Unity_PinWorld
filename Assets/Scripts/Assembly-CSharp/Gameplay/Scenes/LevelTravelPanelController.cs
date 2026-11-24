using System;
using Gameplay.GameInput;
using UnityEngine;
using UnityEngine.UI;

namespace Gameplay.Scenes
{
	public class LevelTravelPanelController : MonoBehaviour
	{
		[SerializeField]
		private Image _panelBoxImage;

		[SerializeField]
		private GameObject _boxHintCorners;

		[SerializeField]
		private GameObject _panelMask;

		[SerializeField]
		private Sprite[] _frames;

		[SerializeField]
		private AnimationCurve _framesCurve;

		[SerializeField]
		private float _openSpeed;

		[SerializeField]
		private float _closeSpeed;

		[SerializeField]
		private BaseSoundSFX _openSFX;

		[SerializeField]
		private BaseSoundSFX _closeSFX;

		[Header("Box/Panel Mode")]
		[SerializeField]
		private RectTransform _scrollViewPanel;

		[SerializeField]
		private RectTransform _scrollViewPanelRectBox;

		[SerializeField]
		private RectTransform _scrollViewPanelRectPanel;

		[SerializeField]
		private AspectRatioFitter _scrollViewAspectRatioFitter;

		[SerializeField]
		private float _scrollViewPanelAspect;

		[SerializeField]
		private float _scrollViewBoxAspect;

		[SerializeField]
		private GameObject[] _objectsOnlyInPanelMode;

		[SerializeField]
		private GameObject[] _objectsOnlyInBoxMode;

		[SerializeField]
		private Behaviour[] _componentsOnlyInPanelMode;

		[SerializeField]
		private QuadScalerRelativeToAnchors _maskQuadScaler;

		[SerializeField]
		private RectTransform _maskRectBox;

		[SerializeField]
		private RectTransform _maskRectPanel;

		[SerializeField]
		private bool _randomizeButtonEnabled;

		[SerializeField]
		private GameObject _randomizeButton;

		[SerializeField]
		private GameObject _scrollUpButton;

		[SerializeField]
		private GameObject _scrollDownButton;

		[NonSerialized]
		public bool m_alwaysOpen;

		private ObjectsPanel _objectsPanel;

		private ObjectPartPlaceHandler _objectPartPlaceHandler;

		private LevelSwitcher _levelSwitcher;

		private NestingLevelManager _nestingLevelManager;

		private GameInputController _gameInputController;

		private float _time;

		private bool _opened;

		private bool _isBoxMode;

		private bool _anyObjectPlaced;

		private GameObject _originalHintCorners;

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void OnPrepareLevelSwitch()
		{
		}

		private void OnPanelStateChanged(BaseObjectsPanel.State prevState, BaseObjectsPanel.State newState)
		{
		}

		private void OnLateObjectPlaced(NestingLevelManager.ItemPair itemPair, ObjectPart objectPart)
		{
		}

		private void SetPanelBoxOpened(bool opened)
		{
		}

		private void Update()
		{
		}

		private void SetBoxMode(bool boxMode)
		{
		}

		private static void CopyRect(RectTransform rect, RectTransform copyFrom)
		{
		}

		public void OnRandomizeClick()
		{
		}
	}
}
