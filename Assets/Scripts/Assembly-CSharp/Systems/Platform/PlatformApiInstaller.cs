using UnityEngine;

namespace Systems.Platform
{
	public sealed class PlatformApiInstaller : MonoBehaviour
	{
		public void InstallBindings()
		{
		}

		private void Bind<T>() where T : BasePlatformApiAccess
		{
		}
	}
}
