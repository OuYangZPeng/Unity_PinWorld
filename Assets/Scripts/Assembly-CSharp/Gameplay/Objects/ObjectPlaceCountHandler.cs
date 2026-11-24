using System;
using Configs;

namespace Gameplay.Objects
{
	public class ObjectPlaceCountHandler : IInitializable, IDisposable
	{
		private const int ACHIEVEMENT_PLACE_COUNT_1 = 100;

		private const int ACHIEVEMENT_PLACE_COUNT_2 = 500;

		private const int ACHIEVEMENT_PLACE_COUNT_3 = 1000;

		private ObjectPartPlaceHandler _objectPartPlaceHandler;

		private ProjectConfig _projectConfig;

		private ProgressManager _progressManager;

		public void Initialize()
		{
		}

		public void Dispose()
		{
		}

		private void OnObjectPlaceByPlayer(NestingLevelManager.ItemPair itemPair, ObjectPart objectPart)
		{
		}
	}
}
