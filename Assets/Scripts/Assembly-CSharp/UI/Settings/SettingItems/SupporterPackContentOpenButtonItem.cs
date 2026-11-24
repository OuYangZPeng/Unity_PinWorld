using System;
using System.Runtime.InteropServices;
using Systems.Platform;
using GameInput;
using UI.HUD;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Settings.SettingItems
{
	public class SupporterPackContentOpenButtonItem : BaseSettingItem
	{
		public enum SupporterPackState
		{
			None = 0,
			NotOwned = 1,
			Downloading = 2,
			Installed = 3
		}

		[Header("Downloading Indicator")]
		[SerializeField]
		private GameObject _downloadingProgressIndicator;

		[SerializeField]
		private RectTransform _downloadingProgressIndicatorAnim;

		[SerializeField]
		private Image _downloadingProgressIndicatorFill;

		[SerializeField]
		private float _rotateSpeed;

		[SerializeField]
		private BonusContentScreenView _bonusContentScreenView;

		[SerializeField]
		private Button _showButton;

		[SerializeField]
		private GameObject _gamepadButtonIcon;

		private BasePlatformApiAccess _platformApiAccess;

		public readonly EnumStateMachine<SupporterPackState> m_installedState;

		private float _timeToNextUpdate;

		private float _currentDownloadRotation;

		public override bool m_isModified => false;

		private void Awake()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		private void OnDestroy()
		{
		}

		protected override void OnInit()
		{
		}

		public override void OnLoad()
		{
		}

		public override void Store()
		{
		}

		public override void Apply()
		{
		}

		public override void Revert()
		{
		}

		public override void OnValueManualUpdated()
		{
		}

		public override void ResetToDefault()
		{
		}

		private void OnButtonClick()
		{
		}

		protected override void OnGamepadActionPressed(bool firstFramePressed)
		{
		}

		private void OnSelectedChanged(bool selected)
		{
		}

		private void OnInputTypeChanged(InputController.InputControllerType inputControllerType)
		{
		}

		private void UpdateGamepadButtonIconVisible()
		{
		}

		private void Update()
		{
		}

		private void RefreshSupporterPackState()
		{
		}

		private void SetDownloadProgress(float progress)
		{
		}

		private void SetState(SupporterPackState state)
		{
		}

		private void OnInstalledStateChanged(SupporterPackState prevState, SupporterPackState newState)
		{
		}

		private void OpenFolderSupporterPackFolder()
		{
		}

		[PreserveSig]
		private static extern IntPtr ShellExecute(IntPtr hwnd, string lpOperation, string lpFile, string lpParameters, string lpDirectory, int nShowCmd);

		private static void OpenFolder(string path)
		{
		}
	}
}
