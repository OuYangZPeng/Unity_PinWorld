using System;
using Data;
using GameInput;
using Steam;
using UI;

namespace Gameplay
{
	public class PauseStateController : IInitializable, IDisposable, ITickable
	{
		public enum State
		{
			InGame = 0,
			InPause = 1
		}

		public readonly EnumStateMachine<State> m_state;

		public readonly SingleChannelValueBoolAnd m_pauseButtonVisible;

		public readonly SingleChannelValueBoolAnd m_pauseButtonInteractable;

		public readonly Message m_onBeforeUnloadLevelFade;

		public bool m_enableMenuButton;

		private NestingLevelManager _levelManager;

		private ActiveScreenController _activeScreenController;

		private LevelProgressController _levelProgressController;

		private int _lastChangedStateFrame;

		private SteamManager _steamManager;

		private InputController _inputController;

		public bool m_isDestroying { get; set; }

		public int m_lastChangedStateFrame => 0;

		public void Initialize()
		{
		}

		public void Dispose()
		{
		}

		private void OnSteamInitialized()
		{
		}

		private void OnOverlayActivated(bool overlayActivated)
		{
		}

		private void OnCurrentControllerDisconnected()
		{
		}

		public void SetPauseState(State state, bool destroying, bool byUser)
		{
		}

		public bool CanTogglePause()
		{
			return false;
		}

		public void Tick()
		{
		}

		public void TogglePause(bool byUser)
		{
		}

		public void SetPauseButtonVisibleByLevel(bool visible)
		{
		}

		public void OnBeforeUnloadLevelFade()
		{
		}
	}
}
