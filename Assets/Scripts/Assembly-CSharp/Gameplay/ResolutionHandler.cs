using System;
using Systems;

namespace Gameplay
{
	public class ResolutionHandler : IInitializable, IDisposable
	{
		private const int FULL_SCALE_PIXEL_COUNT = 3686400;

		private const int FOUR_K_PIXEL_COUNT = 7600000;

		private const float MIN_RENDER_SCALE = 0.75f;

		private ApplicationCallbacks _applicationCallbacks;

		private int _width;

		private int _height;

		private bool _onTheMap;

		public void Initialize()
		{
		}

		public void Dispose()
		{
		}

		private void OnResolutionChanged(int width, int height)
		{
		}

		public void SetOnTheMap(bool onTheMap)
		{
		}

		private void Apply()
		{
		}
	}
}
