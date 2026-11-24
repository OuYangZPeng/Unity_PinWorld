using UI.HUD.PhotoMode;
using UnityEngine;
using UnityEngine.Events;

namespace Gameplay.Components
{
	public class PhotoModeActiveHandler : MonoBehaviour
	{
		[SerializeField]
		private UnityEvent _onActivate;

		[SerializeField]
		private UnityEvent _onDeactivate;

		private PhotoModeController _photoModeController;

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void OnPhotoModeActiveChanged(bool active)
		{
		}
	}
}
