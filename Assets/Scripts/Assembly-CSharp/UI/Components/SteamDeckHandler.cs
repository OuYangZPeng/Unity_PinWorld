using Steam;
using UnityEngine;
using UnityEngine.Events;

namespace UI.Components
{
	public class SteamDeckHandler : MonoBehaviour
	{
		[SerializeField]
		private GameObject[] _steamDeckObjects;

		[SerializeField]
		private GameObject[] _nonSteamDeckObjects;

		[SerializeField]
		private GameObject[] _activateOnSteamDeck;

		[SerializeField]
		private GameObject[] _deactivateOnSteamDeck;

		[SerializeField]
		private UnityEvent _onSteamDeck;

		private SteamManager _steamManager;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnSteamInitialized()
		{
		}

		private void Apply(bool isSteamDeck)
		{
		}
	}
}
