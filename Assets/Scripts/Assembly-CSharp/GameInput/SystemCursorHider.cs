using UnityEngine;

namespace GameInput
{
	public class SystemCursorHider : MonoBehaviour
	{
		public enum Mode
		{
			None = 0,
			AlwaysDisable = 1,
			Toggle = 2
		}

		[SerializeField]
		private bool _dontDestroyOnLoad;

		[SerializeField]
		private Mode _mode;

		private void Awake()
		{
		}

		private void Update()
		{
		}
	}
}
