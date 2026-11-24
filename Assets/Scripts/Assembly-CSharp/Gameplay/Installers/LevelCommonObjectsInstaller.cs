using Gameplay.AdaptiveAssistance;
using UI.HUD;
using UnityEngine;

namespace Gameplay.Installers
{
	public class LevelCommonObjectsInstaller : MonoBehaviour
	{
		[SerializeField]
		private PauseButtonView _pauseButtonView;

		[SerializeField]
		private AdaptiveAssistanceConfig _adaptiveAssistanceConfig;

		public void InstallBindings()
		{
		}
	}
}
