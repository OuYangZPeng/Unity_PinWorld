using Systems;
using Configs;
using UnityEngine;

namespace UI.HUD
{
	public class WatermarkVersionView : MonoBehaviour
	{
		[SerializeField]
		private DemoBuildSettings _demoBuildSettings;

		[SerializeField]
		private GameObject _demoBuildText;

		[SerializeField]
		private GameObject _mainBuildText;

		private Cheats _cheats;

		private bool _deactivateUI;

		private void Awake()
		{
		}

		private void Start()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnWatermarkVisibleChanged(bool isVisible)
		{
		}

		private void OnDeactivateUIChanged(bool deactivateUI)
		{
		}

		private void UpdateVisible()
		{
		}
	}
}
