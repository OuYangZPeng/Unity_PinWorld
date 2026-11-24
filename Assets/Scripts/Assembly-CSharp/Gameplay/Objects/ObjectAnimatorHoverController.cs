using System;
using Gameplay.GameInput;

namespace Gameplay.Objects
{
	public class ObjectAnimatorHoverController : IInitializable, IDisposable
	{

		private GameInputController _gameInputController;

		public void Initialize()
		{
		}

		public void Dispose()
		{
		}

		private void OnCurrentObjectAnimatorChanged(BaseObjectAnimator objectAnimator)
		{
		}
	}
}
