using UnityEngine;

namespace Gameplay.Installers
{
	public class LevelProgressControllerInstaller : MonoBehaviour
	{
		[SerializeField]
		private LevelProgressController.Settings _settings;

		public LevelProgressController.Settings m_settings => null;

		public void InstallBindings()
		{
		}
	}
}
