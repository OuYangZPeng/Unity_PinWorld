using UnityEngine;
using Utils;

namespace Gameplay
{
#if PINWORLD_ENABLE_UTILS_FMOD_DEPENDENT
	public class RenderingLayerMaskChanger : MonoBehaviour, IPrebakeHandler
#else
	public class RenderingLayerMaskChanger : MonoBehaviour
#endif
	{
		private enum ApplyMode
		{
			None = 0,
			OnStart = 1,
			OnPrebake = 2
		}

		[RenderingLayerMask]
		[SerializeField]
		private uint _renderingLayerMask;

		[SerializeField]
		private ApplyMode _applyMode;

		private void Start()
		{
		}

		public void OnPrebake()
		{
		}

		private void UpdateMask(bool recordUndo)
		{
		}
	}
}
