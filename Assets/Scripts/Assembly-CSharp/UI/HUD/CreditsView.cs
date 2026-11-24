using GameInput;
using UnityEngine;
using UnityEngine.Playables;

namespace UI.HUD
{
	public class CreditsView : BaseScreenView
	{
		public Canvas m_canvas;

		public CanvasGroup m_canvasGroup;

		public SoundSFX m_clickSFX;

		public PlayableDirector m_creditsToMainMenu;

		protected override bool m_autoActivateMenuInput => false;

		public override bool m_autoDisableCamera => false;

		public void OnTwitterClick()
		{
		}

		public override void Show()
		{
		}

		public override void Hide()
		{
		}

		public void OnBackClick()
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
