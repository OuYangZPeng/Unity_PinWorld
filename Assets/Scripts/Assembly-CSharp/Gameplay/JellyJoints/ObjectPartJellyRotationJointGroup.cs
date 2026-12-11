using System.Collections.Generic;
using Gameplay.Objects;
using UnityEngine;
using Utils;

namespace Gameplay.JellyJoints
{
#if PINWORLD_ENABLE_UTILS_FMOD_DEPENDENT
	public class ObjectPartJellyRotationJointGroup : BaseObjectAnimator, IPrebakeHandler
#else
	public class ObjectPartJellyRotationJointGroup : BaseObjectAnimator
#endif
	{
		public enum Mode
		{
			OnlyInPanel = 0,
			OnlyInScene = 1,
			Both = 2
		}

		public BaseObjectAnimator m_detachedObjectAnimator;

		public Mode m_mode;

		[Tooltip("Работает только после того как поставим Object Part")]
		public bool m_enableOnlyPlaced;

		[Range(0f, 1f)]
		[SerializeField]
		private float _affectPower;

		public JellyRotationJointConfig m_overrideConfig;

		[Header("Cursor")]
		[SerializeField]
		private float _forceByHover;

		[Min(0.0001f)]
		[SerializeField]
		private float _forceByCursorRadius;

		[SerializeField]
		private float _forceByClick;

		[Min(0.0001f)]
		[SerializeField]
		private float _forceByClickRadius;

		[Min(0f)]
		[SerializeField]
		private float _tapCooldown;

		[SerializeField]
		private BaseHoverReactionView _hoverReactionView;

		[SerializeField]
		private List<JellyRotationJoint> _customJellyJoints;

		[Disable]
		[SerializeField]
		private List<JellyRotationJoint> _jellyJoints;

		[SerializeField]
		private JellyRotationJoint[] _ignoreFromHover;

		[SerializeField]
		private JellyRotationJoint[] _ignoreFromClick;

		[SerializeField]
		private JellyRotationJoint[] _inPanelOnlyJellyJoints;

		[SerializeField]
		private Transform _waitForPlaceObjectContainer;

		[SerializeField]
		private ObjectPart[] _customObjectsForWaitPlace;

		[HideInInspector]
		[SerializeField]
		private ObjectPart[] _waitForPlaceObjects;

		[SerializeField]
		private bool _workInNesting;

		private readonly List<JellyRotationJoint> _hoverJoints;

		private readonly List<JellyRotationJoint> _clickJoints;

		private bool _enabled;

		private bool _allPlaced;

		private bool _isPanelMode;

		private static bool _ShowNonPlacedObjects;

		private float _prevTapTime;

		private int _placedFrame;

		private HoverReactionController _hoverReactionController;

		public float m_affectPower => 0f;

		public float m_forceByHover => 0f;

		public float m_forceByCursorRadius => 0f;

		public float m_forceByClick => 0f;

		public float m_forceByClickRadius => 0f;

		public override bool m_allPlaced => false;

		protected virtual void Awake()
		{
		}

		private void Start()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void OnDestroy()
		{
		}

		public void CloneFromForPanel(ObjectPartJellyRotationJointGroup other)
		{
		}

		public void SetPanelMode()
		{
		}

		private void OnObjectPlace(ObjectPart part, bool playWithSoundAndAnim)
		{
		}

		private bool CheckAllPlaced()
		{
			return false;
		}

		private void UpdateOverrideConfig()
		{
		}

		public void SetOverrideConfig(JellyRotationJointConfig value)
		{
		}

		public void SetAffectPower(float affectPower)
		{
		}

		public void SetWaitForPlaceObjectContainer(Transform container)
		{
		}

		public void OnPrebake()
		{
		}

		private void OnAffectPowerChanged()
		{
		}

		private void OnConfigChanged()
		{
		}

		public override void OnTap(Vector3 point)
		{
		}

		public override void OnHoverStart()
		{
		}

		public void OnHover(Vector3 point, Vector3 force)
		{
		}

		protected virtual void HandleTap(Vector3 point, JellyRotationJoint clickJoint)
		{
		}

		protected virtual void HandleHover(Vector3 point, Vector3 force, JellyRotationJoint hoverJoint, float forcePower)
		{
		}

		private void StartReaction()
		{
		}
	}
}
