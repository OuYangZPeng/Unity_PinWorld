using UnityEngine;

namespace Gameplay
{
	public class DayNightHandler : MonoBehaviour
	{
		[SerializeField]
		private bool _isDay;

		public readonly Message<bool> m_onIsDayChanged;

		public bool m_isDay
		{
			get
			{
				return false;
			}
			set
			{
			}
		}
	}
}
