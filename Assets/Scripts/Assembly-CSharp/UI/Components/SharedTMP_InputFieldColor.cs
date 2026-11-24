using System;

namespace UI.Components
{
	[Serializable]
	public class SharedTMP_InputFieldColor : SharedSelectableColor
	{
		public SharedColorConfig m_selectionColor;

		public SharedColorConfig m_caretColor;

		public override bool Apply(bool applyOverrideToRootPrefabInstance, bool forceUpdate)
		{
			return false;
		}
	}
}
