using UnityEngine;

namespace Gameplay.Components
{
	public class ObjectsSwitcherByPlatform : MonoBehaviour
	{
		private enum Platform
		{
			PC = 0,
			Xbox = 1,
			Switch = 2,
			Playstation = 3
		}

		public GameObject[] m_pc;

		public GameObject[] m_xbox;

		public GameObject[] m_playstation;

		public GameObject[] m_switch;

		private void Awake()
		{
		}

		private void SetActive(GameObject[] objects, bool active)
		{
		}

		private Platform GetCurrentPlatform()
		{
			return Platform.PC;
		}
	}
}
