using System.Collections.Generic;

namespace UI.Sprite
{
	public class SpriteAnimatorUpdater : ITickable
	{

		private SpriteAnimatorSettings _spriteAnimatorSettings;

		private readonly List<ISpriteAnimator> _spriteAnimators;

		private double _nextSwitchTime;

		private static readonly int UNSCALED_TIME;

		public void Tick()
		{
		}

		public void Register(ISpriteAnimator spriteAnimator)
		{
		}

		public void UnRegister(ISpriteAnimator spriteAnimator)
		{
		}
	}
}
