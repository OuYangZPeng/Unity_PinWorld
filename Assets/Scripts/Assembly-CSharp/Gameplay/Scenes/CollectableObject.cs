using System;
using Configs;
using Gameplay.Objects;
using UI.HUD;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;

namespace Gameplay.Scenes
{
	[RequireComponent(typeof(GuidComponent))]
	public class CollectableObject : MonoBehaviour, IClickableObject
	{
		public readonly Message<CollectableObject> m_onCollect;

		[Tooltip("Если в момент запуска, объект уже был поднят, то Custom Target будет сразу отключен.")]
		[SerializeField]
		private bool _autoDisableTargetOnStart;

		[Tooltip("Custom Target будет отключен в момент взятия объекта.")]
		[SerializeField]
		private bool _autoDisableTargetOnCollect;

		[Tooltip("При подборе этот объект отключается. Если не указать, будет использован текущий объект. Нужен если компонент и Target находятся в разных местах")]
		[SerializeField]
		private GameObject _customTarget;

		[SerializeField]
		private GameObject _particlesFX;

		[SerializeField]
		private GameObject _particlesSplash;

		[SerializeField]
		private BaseSoundSFX _customCollectSFX;

		public bool m_useHintPreferredView;

		public HintCameraPosInfo m_hintCameraPosInfo;

		[Tooltip("Какой объект в панельке разблокируется при взятии этого объекта. Т.е. это связь с объектом в панельке")]
		[SerializeField]
		private ObjectPart _unlockObjectPart;

		[SerializeField]
		private ObjectPart[] _additionalAddObjects;

		[Tooltip("Событие срабатывает в момент старта, если объект уже был поднят")]
		[FormerlySerializedAs("_onCollectedAtStart")]
		[SerializeField]
		private UnityEvent _onAlreadyCollectedAtStart;

		[Tooltip("Событие срабатывает в момент старта, если объект не был поднят")]
		[SerializeField]
		private UnityEvent _onNotCollectedAtStart;

		[Tooltip("Событие срабатывает в момент взятия объекта")]
		[SerializeField]
		private UnityEvent _onCollect;

		private LevelProgressController _levelProgressController;

		private CollectableObjectGlobalConfig _globalConfig;

		private ProjectConfig _projectConfig;

		private TakeObjectScreenView _takeObjectScreenView;

		private BaseObjectsPanel _objectsPanel;

		[NonSerialized]
		public DoorObjectAnimator m_doorObjectAnimator;

		private string _saveKey;

		public ObjectPart m_unlockObjectPart => null;

		public ObjectPart[] m_additionalAddObjects => null;

		public bool m_collectEnabled { get; set; }

		public bool m_readyForTake { get; set; }

		public GameObject m_gameObject => null;

		private void Init()
		{
		}

		public void Collect(bool playVibration, bool showTakeScreen, bool withVfxAndSounds)
		{
		}

		private void SetCollected(bool collected, bool autoDisableTarget, bool showUnlockScreen)
		{
		}

		public bool IsCollected()
		{
			return false;
		}

		public void Click()
		{
		}

		public bool CanClick()
		{
			return false;
		}

		private void ValidateObjects(bool logsEnabled, out bool invalidUnlockObject, out bool invalidDontAutoAdd, out bool unlockObjectPartInList)
		{
			invalidUnlockObject = default;
			invalidDontAutoAdd = default;
			unlockObjectPartInList = default;
		}
	}
}
