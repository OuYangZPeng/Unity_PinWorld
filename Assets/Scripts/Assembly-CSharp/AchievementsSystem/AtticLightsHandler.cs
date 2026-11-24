using Common;
using Gameplay.Scenes.Attic;
using UnityEngine;

namespace AchievementsSystem
{
	public class AtticLightsHandler : MonoBehaviour
	{
		[SerializeField]
		private AchievementDefinition _achievementDefinition;

		[SerializeField]
		private AtticLightSwitcher _switcher1;

		[SerializeField]
		private AtticLightSwitcher _switcher2;

		[SerializeField]
		private AtticLightSwitcher _switcher3;

		private readonly CompositeMessagesDynamic _compositeMessages;

		private bool _lightOn1;

		private bool _lightOn2;

		private bool _lightOn3;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnActivateLights1(bool on, bool active)
		{
		}

		private void OnActivateLights2(bool on, bool active)
		{
		}

		private void OnActivateLights3(bool on, bool active)
		{
		}

		private void CheckLights()
		{
		}
	}
}
