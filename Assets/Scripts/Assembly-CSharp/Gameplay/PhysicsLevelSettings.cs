using UnityEngine;

namespace Gameplay
{
	public class PhysicsLevelSettings : MonoBehaviour
	{
		[SerializeField]
		private bool _restoreOnDisable;

		[SerializeField]
		private Vector3 _gravity;

		private Vector3 _storedGravity;

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}
	}
}
