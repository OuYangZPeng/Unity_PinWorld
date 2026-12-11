#if PINWORLD_ENABLE_LOCALIZATION
using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Localization;
using UnityEngine.Localization.PropertyVariants.TrackedObjects;
using UnityEngine.Localization.PropertyVariants.TrackedProperties;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace UI
{
	[Serializable]
	public abstract class BaseTrackedComponent<T> : TrackedObject where T : Component
	{
		public UnityEvent m_changed;

		public override AsyncOperationHandle ApplyLocale(Locale variantLocale, Locale defaultLocale)
		{
			return default;
		}

		protected abstract void HandleProperty(ITrackedProperty property, LocaleIdentifier localeIdentifier, LocaleIdentifier fallbackIdentifier);

		protected abstract void GrabProperties(T target);

		protected abstract void ApplyChanges(T target);
	}
}
#endif
