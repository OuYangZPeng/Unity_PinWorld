using Gameplay.Objects;
using Gameplay.Placing;
using UnityEngine;
using Utils;

namespace Gameplay.Scenes.Attic
{
#if PINWORLD_ENABLE_UTILS_FMOD_DEPENDENT
	public class LightSwitcherTapEffectHandler : MonoBehaviour, IDisableTapEffect, IPrebakeHandler
#else
	public class LightSwitcherTapEffectHandler : MonoBehaviour, IDisableTapEffect
#endif
	{
		public WaitForPlaceHandler m_waitForPlaceHandler;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		public bool IsTapDisabled()
		{
			return false;
		}

		public void OnPrebake()
		{
		}
	}
}
