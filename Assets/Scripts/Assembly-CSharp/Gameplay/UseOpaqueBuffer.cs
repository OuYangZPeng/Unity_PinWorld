using UnityEngine;

namespace Gameplay
{
	public class UseOpaqueBuffer : MonoBehaviour
	{
		[SerializeField]
		private bool _enabled;

		[SerializeField]
		private bool _restoreOnDestroy;

		private bool? _storedEnabled;

		private void OnEnable()
		{
		}

		private void OnDestroy()
		{
		}

		private void UpdateOpaqueTextureEnabled(bool opaqueEnabled)
		{
		}
	}
}
