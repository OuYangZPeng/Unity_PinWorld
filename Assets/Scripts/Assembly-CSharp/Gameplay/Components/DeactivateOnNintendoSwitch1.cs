using UnityEngine;

namespace Gameplay.Components
{
	public class DeactivateOnNintendoSwitch1 : MonoBehaviour
	{
		public enum Mode
		{
			DeactivateOnAwake = 0,
			DeactivateOnEnable = 1
		}

		[SerializeField]
		private Mode _mode;

		[SerializeField]
		private GameObject[] _objectsToDeactivate;

		[SerializeField]
		private Behaviour[] _componentsToDeactivate;

		[SerializeField]
		private Light[] _disableShadows;
	}
}
