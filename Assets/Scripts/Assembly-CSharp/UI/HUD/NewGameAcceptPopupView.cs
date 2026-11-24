using GameInput;
using UnityEngine;
using UnityEngine.UI;

namespace UI.HUD
{
	public class NewGameAcceptPopupView : BaseScreenView
	{
		[SerializeField]
		private Button _yesButton;

		[SerializeField]
		private Button _cancelButton;

		[SerializeField]
		private MainMenuView _mainMenuView;

		[SerializeField]
		private float _delayBeforeUnlockApply;

		private bool _resetting;

		private float _showTime;

		protected override bool m_autoActivateMenuInput => false;

		public override bool m_autoDisableCamera => false;

		protected override void Awake()
		{
		}

		public override void OnFocus(bool focus, IScreen nextScreen)
		{
		}

		public void OnYesClick()
		{
		}

		public void OnCancelClick()
		{
		}

		public override void UpdateBackPressed(InputController inputController)
		{
		}

		public override bool CanTogglePause()
		{
			return false;
		}
	}
}
