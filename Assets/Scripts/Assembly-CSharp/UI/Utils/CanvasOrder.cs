using UnityEngine;
using Utils;

namespace UI.Utils
{
	[RequireComponent(typeof(Canvas))]
#if PINWORLD_ENABLE_UTILS_FMOD_DEPENDENT
	public class CanvasOrder : MonoBehaviour, IBeforePrebakeHandler
#else
	public class CanvasOrder : MonoBehaviour
#endif
	{
		[RequiredField]
		[SerializeField]
		private CanvasOrderListConfig _canvasOrderListConfig;

		[RequiredField]
		[SerializeField]
		private CanvasOrderConfig _canvasOrder;

		[SerializeField]
		private bool _fixOnPrebake;

		public CanvasOrderConfig m_canvasOrderConfig
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		private void Awake()
		{
		}

		public void UpdateCanvasOrder()
		{
		}

		public void OnBeforePrebake()
		{
		}

		public bool IsValid()
		{
			return false;
		}
	}
}
