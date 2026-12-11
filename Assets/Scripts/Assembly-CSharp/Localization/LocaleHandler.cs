using System.Collections.Generic;
using UnityEngine;
#if PINWORLD_ENABLE_LOCALIZATION
using UnityEngine.Localization;
#endif

namespace Localization
{
	public class LocaleHandler : MonoBehaviour
	{
#if PINWORLD_ENABLE_LOCALIZATION
		[SerializeField]
		private Locale[] _locales;
#endif

		[SerializeField]
		private MonoBehaviour[] _componentsToDeactivate;

		[SerializeField]
		private GameObject[] _objectsToDeactivate;

		private readonly HashSet<string> _localeCodes;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

#if PINWORLD_ENABLE_LOCALIZATION
		private void OnLocaleChanged(Locale locale)
		{
		}
#endif
	}
}
