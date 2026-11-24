using Gameplay.Objects;
using UnityEngine;
using UnityEngine.UI;

namespace UI.HUD
{
	public class HintButtonView : MonoBehaviour
	{
		[SerializeField]
		private Animator _animator;

		[SerializeField]
		private Button _button;

		[SerializeField]
		private Animator _hintLabelAnimatorPC;

		[SerializeField]
		private Image[] _images;

		[SerializeField]
		private Color _colorDisable;

		[SerializeField]
		private Color _colorEnable;

		[SerializeField]
		private Color _colorActive;

		[SerializeField]
		private CanvasGroup _gamepadIconCanvasGroup;

		[SerializeField]
		private float _disabledGamepadIconAlpha;

		private NestingLevelManager _levelManager;

		private LevelSwitcher _levelSwitcher;

		private HintSystem _hintSystem;

		private GameCameraController _cameraController;

		private ActiveScreenController _activeScreenController;

		private ObjectsPanel _objectsPanel;

		private static readonly int STATE_PARAM;

		private bool _manualChange;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnStateChanged(HintSystem.State prevState, HintSystem.State newState)
		{
		}

		private void OnHintEnabledSettingChanged(bool hintEnabled)
		{
		}

		private void UpdateState()
		{
		}

		public void OnClick()
		{
		}

		private void Update()
		{
		}

		private void UpdateButtonColor()
		{
		}
	}
}
