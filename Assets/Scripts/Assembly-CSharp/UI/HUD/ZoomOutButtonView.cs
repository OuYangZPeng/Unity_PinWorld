using Data;
using UnityEngine;

namespace UI.HUD
{
	public class ZoomOutButtonView : MonoBehaviour
	{
		[SerializeField]
		private CanvasGroup _canvasGroup;

		[SerializeField]
		private AnimationCurve _animationCurve;

		[SerializeField]
		private float _fadeDuration;

		private ObjectSelection _objectSelection;

		private NestingLevelManager _levelManager;

		private LevelSwitcher _levelSwitcher;

		private GameCameraController _cameraController;

		private float _animCoef;

		private int _switchedLevelFrame;

		private readonly SingleChannelValueBoolAnd _isVisible;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private bool IsVisible()
		{
			return false;
		}

		private void OnCameraZoomOutEnabledChanged(bool value)
		{
		}

		private void OnIsVisibleChanged(bool value)
		{
		}

		private bool IsTopLevelFocusPoint()
		{
			return false;
		}

		public void OnClick()
		{
		}

		private void OnCurrentObjectChanged(ObjectFocusCamera focusCamera)
		{
		}

		private void OnNestingLevelSwitched(NestingObject nestingObject, NestingLevelManager.NestingInfo nestingInfo)
		{
		}

		private void Update()
		{
		}
	}
}
