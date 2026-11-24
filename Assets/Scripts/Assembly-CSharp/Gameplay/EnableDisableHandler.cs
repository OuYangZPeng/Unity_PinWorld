using UnityEngine;
using UnityEngine.Events;

namespace Gameplay
{
	public class EnableDisableHandler : MonoBehaviour
	{
		public UnityEvent m_onEnable;

		public UnityEvent m_onDisable;

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}
	}
}
