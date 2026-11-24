using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Data;
using Rewired;
using Rewired.Components;
using Rewired.ControllerExtensions;
using Rewired.Integration.UnityUI;
using Rewired.Platforms.XboxOne;
using Steam;
using UnityEngine;

namespace GameInput
{
	public class InputController : MonoBehaviour
	{
		public enum InputControllerType
		{
			Mouse = 0,
			Joystick = 1
		}

		[CompilerGenerated]
		private sealed class _003CStart_003Ed__105 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public InputController _003C_003E4__this;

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
			public _003CStart_003Ed__105(int _003C_003E1__state)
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

		private static InputController _Instance;

		public readonly Message<InputControllerType> m_onInputTypeChanged;

		public readonly Message m_onControllerChanged;

		public readonly Message m_onCurrentControllerDisconnected;

		[SerializeField]
		private InputManager _rewiredInputManagerPrefab;

		[SerializeField]
		private Rewired.Components.PlayerMouse _playerMouse;

		[SerializeField]
		private InputControllerConfig _config;

		[SerializeField]
		private RewiredEventSystem _eventSystem;

		[SerializeField]
		private RewiredStandaloneInputModule _inputModule;

		[NonSerialized]
		public bool m_disableMouse;

		public readonly MixedFloatMultiply m_mouseSpeedMultiplier;

		private InputManager _rewiredInputManager;

		private Joystick _currentJoystick;

		private IGamepadTemplate _gamepad;

		private IDualShock4Extension _dualShock4;

		private IDualSenseExtension _dualSense;

		private XboxOneGamepadExtension _xboxOne;

		private NintendoSwitchGamepadExtension _switch;

		private ControllerModelMap.ControllerModel _controllerModel;

		private Player _player;

		private bool _isInitialized;

		private InputControllerType _inputControllerType;

		private Vector3 _virtualMousePos;

		private int _currentCategoryId;

		private readonly Dictionary<int, bool> _mapEnabledDict;

		private bool _virtualCursorVisible;

		private bool _hardwareCursorVisible;

		private float _joystickCursorSpeed;

		private GamepadVibrationController _gamepadVibrationController;

		private IDualSenseTriggerEffect _dualSenseLeftTriggerEffectFeedback;

		private readonly Dictionary<string, ControllerModelMap.ControllerModel> _controllerModelsDict;

		private readonly Dictionary<int, MixedFloatMaxTyped<object>> _mixedMotorLevel;

		private readonly Dictionary<int, MixedFloatMaxTyped<object>> _mixedMotorLevelHigh;

		private readonly Dictionary<int, MixedFloatMaxTyped<object>> _mixedMotorFrequencyLow;

		private readonly Dictionary<int, MixedFloatMaxTyped<object>> _mixedMotorFrequencyHigh;

		private Vector2 _leftStickValue;

		private Vector2 _rightStickValue;

		private int _leftStickUpdatedFrame;

		private int _rightStickUpdatedFrame;

		private int _touchUpdatedFrame;

		private int _touchReleasedFrame;

		private int _disableMouseFrame;

		private Vector2 _storedMousePos;

		private SteamManager _steamManager;

		private Vector2 _prevMousePosition;

		private int _lastCheckAnyInputFrame;

		private bool _checkAnyInputValue;

		private Vector2 _smoothedMouseMoveValue;

		private Vector2? _prevMousePositionForActiveCheck;

		private float _mouseActiveTime;

		private float _gamepadActiveTime;

		private float _lastChangeInputTime;

		private Vector2Int _prevScreenResolution;

		public static readonly SingleChannelValueBoolAnd m_interactionEnabled;

		public static readonly SingleChannelValueBoolAnd m_uiInteractionEnabled;

		public readonly SingleChannelValueBoolOr m_mouseLocked;

		private float? _deadzone01;

		private readonly Touch?[] _touchesByFingers;

		private Touch? _prevTouch;

		private bool _disableSwitchToMouse;

		public static InputController m_Instance => null;

		public RewiredEventSystem m_eventSystem => null;

		public RewiredStandaloneInputModule m_inputModule => null;

		public Rewired.Components.PlayerMouse m_playerMouse => null;

		public Joystick m_currentJoystick => null;

		public IGamepadTemplate m_gamepad => null;

		public IDualShock4Extension m_dualShock4 => null;

		public IDualSenseExtension m_dualSense => null;

		public XboxOneGamepadExtension m_xboxOne => null;

		public NintendoSwitchGamepadExtension m_switch => null;

		public ControllerModelMap.ControllerModel m_controllerModel => ControllerModelMap.ControllerModel.Unknown;

		public Player m_player => null;

		public bool m_isInitialized => false;

		public bool m_virtualCursorVisible
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool m_hardwareCursorVisible
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public InputControllerType m_inputControllerType
		{
			get
			{
				return InputControllerType.Mouse;
			}
			set
			{
			}
		}

		public InputControllerConfig m_config => null;

		public bool m_disableSwitchToMouse
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static bool HasInstance()
		{
			return false;
		}

		private void Awake()
		{
		}

		private void OnUIInteractionEnabledChanged(bool uiInteractionEnabled)
		{
		}

		public void CreateRewired()
		{
		}

		[IteratorStateMachine(typeof(_003CStart_003Ed__105))]
		private IEnumerator Start()
		{
			return null;
		}

		private void Init()
		{
		}

		private void ReInputOnControllerPreDisconnectEvent(ControllerStatusChangedEventArgs args)
		{
		}

		private void OnDisable()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnSteamInitialized()
		{
		}

		private void OnSteamOverlayActivated(bool activated)
		{
		}

		private void Update()
		{
		}

		public float GetGamepadCursorSpeed()
		{
			return 0f;
		}

		private void CheckActiveJoystickChanged()
		{
		}

		private void SetCurrentJoystick(Joystick joystick)
		{
		}

		private void SetDeadzoneForAction(Joystick joystick, int actionId, float deadzone01)
		{
		}

		private void UpdateDeadZone(Joystick joystick, float deadzone01)
		{
		}

		public void UpdateDeadZone(float deadzone01)
		{
		}

		private void UpdateMapsEnabledState()
		{
		}

		public void SetMapEnabled(int categoryId, bool state)
		{
		}

		public int GetActiveMap()
		{
			return 0;
		}

		public void SetActiveMap(int categoryId)
		{
		}

		private void UpdatePlayerMouseEnabled()
		{
		}

		public bool IsInMenu()
		{
			return false;
		}

		public void LockCursorToCurrentPosition(string channel)
		{
		}

		public void UnlockCursor(string channel)
		{
		}

		public void StartVibration(VibrationPresetConfig vibrationPreset)
		{
		}

		public void ClearAdaptiveTriggerLeftLimits()
		{
		}

		public void SetAdaptiveTriggerLeftLimits(byte strength)
		{
		}

		public void SetAdaptiveTriggerLeftLimits(IDualSenseTriggerEffect triggerEffect)
		{
		}

		private ControllerModelMap.ControllerModel GetControllerModelByGuid(string guid)
		{
			return ControllerModelMap.ControllerModel.Unknown;
		}

		public void SetVibration(object channel, Joystick joystick, int motorIndex, float motorLevel)
		{
		}

		public void SetVibrationSwitch(object channel, int motorIndex, float amplitudeLow, float frequencyLow, float amplitudeHigh, float frequencyHigh)
		{
		}

		public void StopVibration(object channel, Joystick joystick)
		{
		}

		public Vector2 GetLeftStick()
		{
			return default;
		}

		public Vector2 GetRightStick()
		{
			return default;
		}

		private void UpdateTouches()
		{
		}

		public Touch? GetTouch(bool includeLastFrame = false)
		{
			return null;
		}

		public Touch? GetTouch(int fingerId, bool includeLastFrame = false)
		{
			return null;
		}

		public bool CheckAnyInput()
		{
			return false;
		}

		private bool CheckAnyInput_internal()
		{
			return false;
		}

		public Vector2 GetCursorPos()
		{
			return default;
		}

		public ControllerModelMap.ControllerModel GetAnyConnectedControllerType(out Joystick foundJoystick)
		{
			foundJoystick = null;
			return ControllerModelMap.ControllerModel.Unknown;
		}

		public float GetGamepadActiveTimePercentage()
		{
			return 0f;
		}

		public float GetGamepadActiveTimePercentage100()
		{
			return 0f;
		}

		public bool GetMouseOrTouchDown()
		{
			return false;
		}

		public bool GetMouseOrTouch()
		{
			return false;
		}

		public bool GetMouseOrTouchUp()
		{
			return false;
		}
	}
}
