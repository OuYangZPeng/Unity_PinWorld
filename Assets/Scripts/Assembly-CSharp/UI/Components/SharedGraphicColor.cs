using System;

namespace UI.Components
{
	[Serializable]
	public class SharedGraphicColor : BaseSharedColor
	{
		public SharedColorConfig m_color;

		public override bool Apply(bool applyOverrideToRootPrefabInstance, bool forceUpdate)
		{
			return false;
		}
	}
}
