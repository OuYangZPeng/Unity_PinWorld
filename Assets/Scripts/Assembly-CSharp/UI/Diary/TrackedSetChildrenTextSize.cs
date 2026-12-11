#if PINWORLD_ENABLE_LOCALIZATION
using System;
using System.Collections.Generic;
using UnityEngine.Localization;
using UnityEngine.Localization.PropertyVariants;
using UnityEngine.Localization.PropertyVariants.TrackedObjects;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace UI.Diary
{
	[Serializable]
	[DisplayName("SetChildrenTextSize", null)]
	[CustomTrackedObject(typeof(SetChildrenTextSize), false)]
	public class TrackedSetChildrenTextSize : TrackedObject
	{
		private float _fontSizeToApply;

		private float _characterSpacingToApply;

		private Dictionary<string, Action<float>> _propertyHandlers;

		protected virtual void AddPropertyHandlers(Dictionary<string, Action<float>> handlers)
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
	}
}
#endif
