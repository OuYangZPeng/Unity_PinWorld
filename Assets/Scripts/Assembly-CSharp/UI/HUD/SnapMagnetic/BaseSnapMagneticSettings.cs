using Configs;
using UnityEngine;

namespace UI.HUD.SnapMagnetic
{
	public abstract class BaseSnapMagneticSettings : ScriptableObject
	{
		public abstract BaseSnapMagneticController CreateSnapMagneticController(ProjectConfig projectConfig);
	}
}
