using Configs;
using UnityEngine;

namespace AchievementsSystem
{
	public class UnpackItHandler : MonoBehaviour
	{

		private ObjectsPanel _objectsPanel;

		private ProjectConfig _projectConfig;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnPanelStateChanged(BaseObjectsPanel.State prevState, BaseObjectsPanel.State newState)
		{
		}
	}
}
