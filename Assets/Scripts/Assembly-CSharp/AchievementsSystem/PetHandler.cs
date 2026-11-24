using Configs;
using Gameplay.Objects;
using UnityEngine;

namespace AchievementsSystem
{
	public class PetHandler : MonoBehaviour
	{
		[SerializeField]
		private BaseHoverReactionView _hoverReactionView;

		private ProjectConfig _projectConfig;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnReactionShow()
		{
		}
	}
}
