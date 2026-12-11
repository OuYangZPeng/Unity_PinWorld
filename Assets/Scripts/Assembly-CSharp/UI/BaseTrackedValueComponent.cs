#if PINWORLD_ENABLE_LOCALIZATION
using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.PropertyVariants.TrackedProperties;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace UI
{
	[Serializable]
	public abstract class BaseTrackedValueComponent<T> : BaseTrackedComponent<T> where T : Component
	{
		private static Dictionary<string, FieldInfo> _SupportedValueFields;

		private Dictionary<string, object> _values;

		static BaseTrackedValueComponent()
		{
		}

		public override bool CanTrackProperty(string propertyPath)
		{
			return false;
		}

		public override AsyncOperationHandle ApplyLocale(Locale variantLocale, Locale defaultLocale)
		{
			return default;
		}

		protected override void HandleProperty(ITrackedProperty property, LocaleIdentifier localeIdentifier, LocaleIdentifier fallbackIdentifier)
		{
		}

		protected override void GrabProperties(T target)
		{
		}

		protected override void ApplyChanges(T target)
		{
		}

		protected virtual bool IsSupportedField(string fieldName)
		{
			return false;
		}

		private static void FillSupportedFields()
		{
		}

		private static void GetSupportedFields(FieldInfo[] fields)
		{
		}
	}
}
#endif
