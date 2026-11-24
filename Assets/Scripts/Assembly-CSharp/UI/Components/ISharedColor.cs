using UnityEngine;

namespace UI.Components
{
	public interface ISharedColor
	{
		Component m_component { get; set; }

		void Init(Component component);

		bool Apply(bool applyOverrideToRootPrefabInstance, bool forceUpdate);

		bool ComponentTypeChanged();
	}
}
