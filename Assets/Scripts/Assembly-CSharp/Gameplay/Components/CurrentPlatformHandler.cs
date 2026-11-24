using UnityEngine;
using UnityEngine.Events;

namespace Gameplay.Components
{
	public class CurrentPlatformHandler : MonoBehaviour
	{
		[SerializeField]
		private UnityEvent _prepare;

		[SerializeField]
		private UnityEvent _onSwitch1;

		private void Awake()
		{
		}
	}
}
