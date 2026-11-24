using UnityEngine;

namespace Gameplay.Components
{
	public class DeactivateOnPlay : MonoBehaviour
	{
		[SerializeField]
		private bool _deactivateSelf;

		[SerializeField]
		private GameObject[] _gameObjectsToDeactivate;

		private void Awake()
		{
		}
	}
}
