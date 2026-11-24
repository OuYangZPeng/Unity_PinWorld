using UnityEngine;

namespace GameInput
{
	public class ControlsImageSwitcherByControllerType : MonoBehaviour
	{
		public GameObject[] m_xboxObjects;

		public GameObject[] m_playstationObjects;

		public GameObject[] m_playstation5Objects;

		public GameObject[] m_nintendoSwitchObjects;

		public bool m_allowSteamDeck;

		public GameObject[] m_steamDeckObjects;

		private InputController _inputController;

		private GameObject[] _currentList;

		private ControllerModelMap.ControllerModel _lastController;

		private bool _isDualsense;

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
