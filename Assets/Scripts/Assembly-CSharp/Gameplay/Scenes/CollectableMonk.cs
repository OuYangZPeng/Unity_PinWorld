using AchievementsSystem;
using Configs;
using Gameplay.Objects;
using UI.HUD;
using UniLabs.LogRange;
using UnityEngine;

namespace Gameplay.Scenes
{
	public class CollectableMonk : MonoBehaviour, IClickableObject
	{
		public readonly Message<CollectableMonk> m_onCollect;

		[SerializeField]
		private AchievementMonksGlobalHandler.MonkName _monkName;

		[Tooltip("При подборе этот объект отключается. Если не указать, будет использован текущий объект. Нужен если компонент и Target находятся в разных местах")]
		[SerializeField]
		private GameObject _customTarget;

		[SerializeField]
		private GameObject _particlesFX;

		[SerializeField]
		private GameObject _particlesSplash;

		[SerializeField]
		private Transform _visualOnScreen;

		[SerializeField]
		private float _scaleInPanel;

		[SerializeField]
		private BaseSoundSFX _customCollectSFX;

		private CollectableObjectGlobalConfig _globalConfig;

		private ProjectConfig _projectConfig;

		private DemoBuildSettings _demoBuildSettings;

		private TakeMonkScreenView _takeMonkScreenView;

		private BaseObjectsPanel _objectsPanel;

		private AchievementMonksGlobalHandler _achievementMonksGlobalHandler;

		private bool _collected;

		public AchievementMonksGlobalHandler.MonkName m_monkName => AchievementMonksGlobalHandler.MonkName.Room;

		public Transform m_visualOnScreen => null;

		[LogRange(0.3f, 1f, 2f)]
		public float m_scaleInPanel => 0f;

		public bool m_collectEnabled { get; set; }

		public GameObject m_gameObject => null;

		private void Start()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnAchievementsInitialized()
		{
		}

		public void Collect(bool playVibration, bool showTakeScreen, bool withVfxAndSounds)
		{
		}

		private void SetCollected(bool collected, bool showUnlockScreen)
		{
		}

		public void Click()
		{
		}

		public bool CanClick()
		{
			return false;
		}
	}
}
