using System;

namespace UI.Components
{
	[Serializable]
	public class SharedSelectableColor : BaseSharedColor
	{
		public SharedColorConfig m_normalColor;

		public SharedColorConfig m_highlightedColor;

		public SharedColorConfig m_pressedColor;

		public SharedColorConfig m_selectedColor;

		public SharedColorConfig m_disabledColor;

		public override bool Apply(bool applyOverrideToRootPrefabInstance, bool forceUpdate)
		{
			return false;
		}
	}
}
