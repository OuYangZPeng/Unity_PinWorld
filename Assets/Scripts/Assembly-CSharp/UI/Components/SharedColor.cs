using System;
using System.Collections.Generic;
using UnityEngine;
using Utilities.ExecutionOrderControl.Attributes;
using Utils;

namespace UI.Components
{
	[ExecuteBefore(typeof(LevelObjectsLoader))]
#if PINWORLD_ENABLE_UTILS_FMOD_DEPENDENT
	public class SharedColor : MonoBehaviour, IPrebakeHandler
#else
	public class SharedColor : MonoBehaviour
#endif
	{
		[Serializable]
		public class ComponentInfo
		{
			[SerializeReference]
			public ISharedColor m_sharedColor;

			public ComponentInfo(Component component, ISharedColor sharedColor)
			{
			}
		}

		public class CreateSharedColorInfo
		{
			public readonly Type m_componentType;

			public readonly Func<Component, ISharedColor> m_createSharedColor;

			public CreateSharedColorInfo(Type componentType, Func<Component, ISharedColor> createSharedColor)
			{
			}
		}

		[Tooltip("Отключить автоприменение к инстансам в Edit Mode")]
		public bool m_disableForPrefabInstances;

		[Tooltip("Менять значение в корневом префабе а не в инстансе")]
		public bool m_applyOverrideToRootPrefabInstance;

		public List<ComponentInfo> m_componentInfos;

		private void Awake()
		{
		}

		public void OnPrebake()
		{
		}

		private ComponentInfo GetExistsInfo(Component component)
		{
			return null;
		}

		public void Apply(bool applyToPrefabs, bool forceUpdate)
		{
		}
	}
}
