using UnityEngine;

namespace Gameplay.Objects
{
	[CreateAssetMenu(fileName = "GlobalConfigsInstaller", menuName = "Installers/GlobalConfigsInstaller", order = 0)]
	public class GlobalConfigsInstaller : ScriptableObject
	{
		[SerializeField]
		private IgnoreGrayscaleMaterialsConfig _globalIgnoreGrayscaleMaterialConfig;

		public void InstallBindings()
		{
		}
	}
}
