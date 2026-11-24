#if WOODO_ENABLE_LOCALIZATION
using System;
using UnityEngine;
using UnityEngine.Localization.PropertyVariants;

namespace UI
{
#if WOODO_ENABLE_UTILS_FMOD_DEPENDENT
	[Serializable]
	[CustomTrackedObject(typeof(MonoBehaviour), true)]
	public class TrackedAnyMonoBehaviour : BaseTrackedValueComponent<TextMeshProLayoutElement>
	{
	}
#endif
}
#endif
