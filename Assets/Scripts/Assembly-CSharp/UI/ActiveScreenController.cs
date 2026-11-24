using System.Collections.Generic;
using C5;
using GameInput;

namespace UI
{
	public class ActiveScreenController : IInitializable, ITickable
	{
		public readonly Message<IScreen> m_onActiveScreenChanged;

		private readonly System.Collections.Generic.HashSet<IScreen> _screens;

		private readonly ArrayList<IScreen> _screenStack;

		private InputController _inputController;

		private int _screenFocusFrame;

		public void Initialize()
		{
		}

		public void Clear()
		{
		}

		public void AddScreen(IScreen screen)
		{
		}

		public IScreen GetCurrentScreen()
		{
			return null;
		}

		public bool IsFocused(IScreen screen)
		{
			return false;
		}

		public void TryRemoveScreen(IScreen screen)
		{
		}

		public void RemoveScreen(IScreen screen)
		{
		}

		private void RemoveScreenInternal(IScreen screen)
		{
		}

		public void Tick()
		{
		}

		public bool FocusedInThisFrame()
		{
			return false;
		}
	}
}
