using UnityEngine;

namespace Gameplay.Components
{
	public class DeactivateBeforeUnloadLevelByPause : MonoBehaviour
	{
		[SerializeField]
		private bool _deactivateSelf;

		[SerializeField]
		private GameObject[] _deactivateBeforeUnloadFade;

		private PauseStateController _pauseStateController;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnBeforeUnloadLevelFade()
		{
		}
	}
}
