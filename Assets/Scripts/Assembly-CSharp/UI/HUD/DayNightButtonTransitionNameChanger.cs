using Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace UI.HUD
{
	[RequireComponent(typeof(Button))]
	public class DayNightButtonTransitionNameChanger : MonoBehaviour
	{
		[SerializeField]
		private string _normalTriggerDay;

		[SerializeField]
		private string _highlightedTriggerDay;

		[SerializeField]
		private string _pressedTriggerDay;

		[SerializeField]
		private string _selectedTriggerDay;

		[SerializeField]
		private string _disabledTriggerDay;

		[SerializeField]
		private string _normalTriggerNight;

		[SerializeField]
		private string _highlightedTriggerNight;

		[SerializeField]
		private string _pressedTriggerNight;

		[SerializeField]
		private string _selectedTriggerNight;

		[SerializeField]
		private string _disabledTriggerNight;

		private DayNightHandler _dayNightHandler;

		private Button _button;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnIsDayChanged(bool isDay)
		{
		}
	}
}
