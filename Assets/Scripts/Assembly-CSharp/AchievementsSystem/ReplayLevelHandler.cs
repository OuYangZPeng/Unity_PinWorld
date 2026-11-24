using System;
using Configs;
using Gameplay;

namespace AchievementsSystem
{
	public class ReplayLevelHandler : IInitializable, IDisposable, ITickable
	{

		private LevelProgressController _levelProgressController;

		private ProjectConfig _projectConfig;

		private int _delayTicks;

		public void Initialize()
		{
		}

		public void Dispose()
		{
		}

		public void Tick()
		{
		}
	}
}
