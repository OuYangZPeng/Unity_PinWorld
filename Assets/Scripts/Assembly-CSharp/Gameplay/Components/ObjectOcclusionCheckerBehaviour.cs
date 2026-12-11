using UnityEngine;
using Utils;

namespace Gameplay.Components
{
	[DisallowMultipleComponent]
#if PINWORLD_ENABLE_UTILS_FMOD_DEPENDENT
	public class ObjectOcclusionCheckerBehaviour : MonoBehaviour, IBeforePrebakeHandler, IPrebakeHandler
#else
	public class ObjectOcclusionCheckerBehaviour : MonoBehaviour
#endif
	{
		public ObjectOcclusionChecker m_objectOcclusionChecker;

		public void OnBeforePrebake()
		{
		}

		public void OnPrebake()
		{
		}

		private void Generate()
		{
		}
	}
}
