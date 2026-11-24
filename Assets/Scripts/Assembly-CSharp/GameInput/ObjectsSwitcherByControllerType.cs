using UnityEngine;

namespace GameInput
{
	public class ObjectsSwitcherByControllerType : MonoBehaviour
	{
		public GameObject[] m_mouseObjects;

		public bool m_useAnyGamepad;

		public GameObject[] m_anyGamepadObjects;

		public GameObject[] m_xboxObjects;

		public GameObject[] m_playstationObjects;

		public GameObject[] m_nintendoSwitchObjects;

		public bool m_allowSteamDeck;

		public GameObject[] m_steamDeckObjects;

		private InputController _inputController;

		private GameObject[] _currentList;

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void OnSteamInitialized()
		{
		}

		private void OnInputControllerChanged()
		{
		}

		private void UpdateObjects()
		{
		}

		private bool IsSteamDeck()
		{
			return false;
		}

		private void SetActiveObjects(GameObject[] objects)
		{
		}
	}
}
