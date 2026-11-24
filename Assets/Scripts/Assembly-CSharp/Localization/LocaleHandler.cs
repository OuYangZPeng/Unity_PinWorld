using System.Collections.Generic;
using UnityEngine;
#if WOODO_ENABLE_LOCALIZATION
using UnityEngine.Localization;
#endif

namespace Localization
{
	public class LocaleHandler : MonoBehaviour
	{
#if WOODO_ENABLE_LOCALIZATION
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

#if WOODO_ENABLE_LOCALIZATION
		private void OnLocaleChanged(Locale locale)
		{
		}
#endif
	}
}
