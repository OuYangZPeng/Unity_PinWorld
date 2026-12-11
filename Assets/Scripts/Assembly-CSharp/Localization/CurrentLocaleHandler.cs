using System;
#if PINWORLD_ENABLE_LOCALIZATION
using UnityEngine.Localization;
#endif

namespace Localization
{
	public class CurrentLocaleHandler : IInitializable, IDisposable
	{
		public void Initialize()
		{
		}

		public void Dispose()
		{
		}

#if PINWORLD_ENABLE_LOCALIZATION
		private void OnLocaleChanged(Locale locale)
		{
		}
#endif
	}
}
