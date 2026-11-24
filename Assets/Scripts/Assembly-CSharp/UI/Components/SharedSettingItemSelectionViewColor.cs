using System;
using UnityEngine;

namespace UI.Components
{
	[Serializable]
	public class SharedSettingItemSelectionViewColor : SharedSelectableColor
	{
		[Space]
		public SharedColorConfig m_textNormalColor;

		public SharedColorConfig m_textHoverColor;

		public SharedColorConfig m_glowNormalColor;

		public SharedColorConfig m_glowHoverColor;

		public override bool Apply(bool applyOverrideToRootPrefabInstance, bool forceUpdate)
		{
			return false;
		}
	}
}
