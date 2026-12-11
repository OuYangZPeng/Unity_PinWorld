using UnityEngine;
using Utils;

namespace Lightmapping
{
	[ExecuteInEditMode]
#if PINWORLD_ENABLE_UTILS_FMOD_DEPENDENT
	public class CustomLightmaps : MonoBehaviour, IPrebakeHandler
#else
	public class CustomLightmaps : MonoBehaviour
#endif
	{
		public void OnPrebake()
		{
		}
	}
}
