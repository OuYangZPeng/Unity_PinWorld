using System.Collections.Generic;
using Gameplay;
using UnityEngine;
using Utilities.ExecutionOrderControl.Attributes;
using Utils;

namespace UI.Components
{
	[ExecuteBefore(typeof(LevelObjectsLoader))]
#if PINWORLD_ENABLE_UTILS_FMOD_DEPENDENT
	public class SharedColorDayNight : MonoBehaviour, IPrebakeHandler
#else
	public class SharedColorDayNight : MonoBehaviour
#endif
	{
		public enum Mode
		{
			ForceUseDay = 0,
			ForceUseNight = 1,
			Auto = 2
		}

		[Tooltip("Отключить автоприменение к инстансам в Edit Mode")]
		public bool m_disableForPrefabInstances;

		[Tooltip("Менять значение в корневом префабе а не в инстансе")]
		public bool m_applyOverrideToRootPrefabInstance;

		public Mode m_mode;

		public List<SharedColor.ComponentInfo> m_componentInfosDay;

		public List<SharedColor.ComponentInfo> m_componentInfosNight;

		private DayNightHandler _dayNightController;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnIsDayChanged(bool isDay)
		{
		}

		public void OnPrebake()
		{
		}

		private SharedColor.ComponentInfo GetExistsInfo(List<SharedColor.ComponentInfo> componentInfos, Component component)
		{
			return null;
		}

		public void Apply(bool applyToPrefabs, bool forceUpdate)
		{
		}

		private void Apply(List<SharedColor.ComponentInfo> componentInfos, bool applyToPrefabs, bool forceUpdate)
		{
		}
	}
}
