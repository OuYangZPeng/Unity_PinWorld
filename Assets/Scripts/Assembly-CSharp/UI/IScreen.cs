using GameInput;

namespace UI
{
	public interface IScreen
	{
		bool m_autoDisableCamera { get; }

		void OnFocus(bool focus, IScreen nextScreen);

		void OnUpdate(InputController inputController);

		void UpdateBackPressed(InputController inputController);

		bool CanTogglePause();
	}
}
