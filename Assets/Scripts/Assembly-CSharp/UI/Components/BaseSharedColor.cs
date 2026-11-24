using System;
using UnityEngine;

namespace UI.Components
{
	[Serializable]
	public abstract class BaseSharedColor : ISharedColor
	{
		[SerializeField]
		private Component _component;

		[HideInInspector]
		[SerializeField]
		private string _componentType;

		public Component m_component
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public void Init(Component component)
		{
		}

		public bool ComponentTypeChanged()
		{
			return false;
		}

		public abstract bool Apply(bool applyOverrideToRootPrefabInstance, bool forceUpdate);

		protected void ApplyChangedOverrideToRoot<T>(bool applyOverrideToRootPrefabInstance, string propertyName, T newValue)
		{
		}
	}
}
