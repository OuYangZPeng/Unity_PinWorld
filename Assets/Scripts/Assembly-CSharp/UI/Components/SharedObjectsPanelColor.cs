using System;

namespace UI.Components
{
	[Serializable]
	public class SharedObjectsPanelColor : BaseSharedColor
	{
		public SharedColorConfig m_outlineColorNormal;

		public SharedColorConfig m_outlineColorHovered;

		public SharedColorConfig m_outlineColorHint;

		public SharedColorConfig m_backColorHint;

		public override bool Apply(bool applyOverrideToRootPrefabInstance, bool forceUpdate)
		{
			return false;
		}
	}
}
