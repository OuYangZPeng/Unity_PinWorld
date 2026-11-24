using UnityEngine;
using UnityEngine.Events;

namespace Gameplay.Scenes.Backpack
{
	public class FlashlightSwitcherHandler : MonoBehaviour
	{
		[SerializeField]
		private FlashlightSwitcher _flashlightSwitcher;

		[SerializeField]
		private UnityEvent _onToggleOn;

		[SerializeField]
		private UnityEvent _onToggleOff;

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void OnSwitchLight(bool toggledOn, bool active)
		{
		}
	}
}
