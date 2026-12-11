using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using Configs;
using GameInput;
using Gameplay;
using Steam;
using UI.Components;
using UI.Settings;
using UnityEngine;
using UnityEngine.Rendering;
#if PINWORLD_ENABLE_URP_RENDERGRAPH
using UnityEngine.Rendering.Universal;
#endif
using UnityEngine.UI;

namespace UI.HUD.PhotoMode
{
	public class PhotoModeView : MonoBehaviour, IScreen
	{
		[Serializable]
		public class SelectableInfo
		{
			public ExtendedSelectable m_selectable;

			public RectTransform m_selectableRect;

			public Selectable m_leftPos;

			public Selectable m_rightPos;

			public Selectable m_upPos;

			public Selectable m_downPos;
		}

		[CompilerGenerated]
		private sealed class _003CTakeScreenshotCoroutine_003Ed__56 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public PhotoModeView _003C_003E4__this;

			public bool addLogo;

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
			public _003CTakeScreenshotCoroutine_003Ed__56(int _003C_003E1__state)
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
		private sealed class _003CTakeScreenshotPauseCoroutine_003Ed__55 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public PhotoModeView _003C_003E4__this;

			public bool addLogo;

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
			public _003CTakeScreenshotPauseCoroutine_003Ed__55(int _003C_003E1__state)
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

		private const string CHANNEL_KEY = "PhotoModeView";

		[SerializeField]
		private bool _enableInThisLevel;

		[SerializeField]
		private bool _enableWatermark;

		[SerializeField]
		private float _delayBeforeShowActivateButton;

#if PINWORLD_ENABLE_URP_RENDERGRAPH
		[SerializeField]
		private Volume _colorVolume;
#endif

		[SerializeField]
		private Button _activateButton;

		[SerializeField]
		private Button _folderButton;

		[SerializeField]
		private SettingItemSelectionView _folderButtonItem;

		[SerializeField]
		private Button _deactivateButton;

		[SerializeField]
		private Button _screenshotButton;

		[SerializeField]
		private Button _tutorialButton;

		[SerializeField]
		private bool _autoOpenTutorial;

		[SerializeField]
		private SelectableInfo[] _selectableInfos;

		[SerializeField]
		private Canvas _activeCanvas;

		[SerializeField]
		private Canvas _inactiveCanvas;

		[SerializeField]
		private Camera _screenshotCamera;

		[SerializeField]
		private RawImage _logoWatermark;

		[SerializeField]
		private Material _watermarkMaterial;

		[SerializeField]
		private RectTransform _buttonsRect;

		[SerializeField]
		private bool _saveAsJpg;

		[Range(1f, 100f)]
		[SerializeField]
		private int _jpgQuality;

		[Header("Flash")]
		[SerializeField]
		private CanvasGroup _flashCanvasGroup;

		[SerializeField]
		private BaseSoundSFX _flashSound;

		[SerializeField]
		private float _flashDuration;

		[SerializeField]
		private AnimationCurve _flashAlphaCurve;

		[Header("Tutorial")]
		[SerializeField]
		private PhotoModeTutorialView _photoModeTutorialView;

		private PhotoModeController _photoModeController;

		private ActiveScreenController _activeScreenController;

		private GameCameraController _gameCameraController;

		private PauseStateController _pauseStateController;

		private DemoBuildSettings _demoBuildSettings;

		public readonly Message m_onScreenshot;

		private bool _screenshotTaking;

		private Camera _mainCamera;

		private int _colorVolumeLayer;

		private Material _blitMaterial;

		private InputController _inputController;

		private bool _showed;

		private float _timeBeforeShowActivateButton;

		private bool _canActivate;

		private GameObject _lastSelectedGameObject;

		private readonly HashSet<GameObject> _nullSelectables;

		private SteamManager _steamManager;

		[NonSerialized]
		public bool m_addLogo;

		private static readonly Type CAMERA_DATA_TYPE;

		private static readonly FieldInfo RENDERER_INDEX_FIELD;

		private static readonly Vector3[] CORNERS;

		public bool m_autoDisableCamera => false;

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

		private void OnTutorialClicked()
		{
		}

		private void OnFolderClicked()
		{
		}

		private void OnScreenshotClicked()
		{
		}

		private void OnScreenshotBySteam()
		{
		}

		[IteratorStateMachine(typeof(_003CTakeScreenshotPauseCoroutine_003Ed__55))]
		private IEnumerator TakeScreenshotPauseCoroutine(bool addLogo)
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CTakeScreenshotCoroutine_003Ed__56))]
		private IEnumerator TakeScreenshotCoroutine(bool addLogo)
		{
			return null;
		}

		private void SaveScreenshotToSteam(Texture2D screenshot)
		{
		}

		private void SaveScreenshotToDesktop(Texture2D screenshot)
		{
		}

		private void OnCanActivateChanged(bool canActivate)
		{
		}

		private void OnActiveChanged(bool active)
		{
		}

		private bool CanActivate()
		{
			return false;
		}

		private void UpdateActive()
		{
		}

		private void UpdateFolderButtonEnabled()
		{
		}

		private void OnActivateClicked()
		{
		}

		private void OnDeactivateClicked()
		{
		}

		private bool EscapeClicked()
		{
			return false;
		}

		private void CaptureCamera(bool invertY, bool addLogo, Action<Texture2D> saveCallback)
		{
		}

		private void SetupBlitMat(Texture rt, bool invertY, Color logoColor)
		{
		}

#if PINWORLD_ENABLE_URP_RENDERGRAPH
		public static int TryGetRendererIndex(UniversalAdditionalCameraData cameraData)
		{
			return 0;
		}
#endif

		private void CaptureScreen(bool invertY, bool addLogo, Action<Texture2D> saveCallback)
		{
		}

		private Vector4 CalcLogoRect()
		{
			return default;
		}

		private void SetShowed(bool showed)
		{
		}

		private void Update()
		{
		}

		public void OnFocus(bool focus, IScreen nextScreen)
		{
		}

		public void OnUpdate(InputController inputController)
		{
		}

		private SelectableInfo GetNearSelectable(Vector2 cursorPos)
		{
			return null;
		}

		private float GetSqrDistanceToRect(Vector2 point, RectTransform rect)
		{
			return 0f;
		}

		public void UpdateBackPressed(InputController inputController)
		{
		}

		public bool CanTogglePause()
		{
			return false;
		}

		private string GetFolderPath()
		{
			return null;
		}

		private void OpenFolder(string folderPath)
		{
		}

		private void SetMenuMode(bool menuMode)
		{
		}

		private void OnActiveScreenChanged(IScreen screen)
		{
		}
	}
}
