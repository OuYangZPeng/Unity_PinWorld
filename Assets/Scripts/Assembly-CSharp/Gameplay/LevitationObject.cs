using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Gameplay.JellyJoints;
using Gameplay.Scenes;
using Lightmapping;
using UnityEngine;

namespace Gameplay
{
	public class LevitationObject : LevitationOrGravitationObjectBase, ILightmapBakeHandler
	{
		public bool m_ignore;

		public bool m_ignoreTargetObjectPartToo;

		[Range(0.01f, 3f)]
		public float m_scale;

		[Header("Idle Animation")]
		[Range(0f, 10f)]
		public float m_amplitude;

		[Min(0f)]
		[SerializeField]
		private float _animSpeedPos;

		[Min(0f)]
		[SerializeField]
		private float _animSpeedRotation;

		[Header("Tornado")]
		public Vector3 m_tornadoCenter;

		public bool m_enableTornado;

		public float m_tornadoSpeed;

		public bool m_disableCastShadowsWhenBake;

		public bool m_disableCastShadowsAtRuntime;

		[HideInInspector]
		[SerializeField]
		private bool m_assembled;

		[HideInInspector]
		[SerializeField]
		private List<CollectableObject> _collectableObjects;

		private bool _initialized;

		private Vector3 _initialPosition;

		private Vector3 _notChangedInitialPosition;

		private Vector3 _positionOffset;

		private Vector3 _force;

		private Quaternion _initialRotation;

		private Vector3 _rotationOffset;

		private float _randomPosX;

		private float _randomPosY;

		private float _randomPosZ;

		private float _randomRotX;

		private float _randomRotY;

		private float _randomRotZ;

		private NestingLevelManager.ItemPair _itemPair;

		private ObjectPartJellyRotationJointGroup _jellyRotationJointGroup;

		private bool _isVisible;

		private float _time;

		public Vector3 m_initialPos
		{
			get
			{
				return default;
			}
			set
			{
			}
		}

		public override ObjectPartJellyRotationJointGroup m_jellyRotationJointGroup => null;

		public Quaternion m_initialRotation => default;

		public bool m_hasInitialPos { get; private set; }

		public Vector3 m_notChangedInitialPosition => default;

		public Vector3 m_initialIdlePosition => default;

		public List<CollectableObject> m_collectableObjects => null;

		public override bool m_isDraggable => false;

		public override bool m_allAssembled => false;

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void Init()
		{
		}

		public void UpdateVisible(int containerNestingLevel)
		{
		}

		public void RevertGrayscale()
		{
		}

		public void SetAssembled(bool value = true)
		{
		}

		public void SetInitialPosRot(Vector3 pos, Quaternion rot)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public override bool CloneCanPlace()
		{
			return false;
		}

		public override void SetItemPair(NestingLevelManager.ItemPair itemPair)
		{
		}

		public bool HasAnyNotCollectedObject()
		{
			return false;
		}

		public void UpdateAnim(Vector3 force, float forceDrag)
		{
		}

		public Quaternion GetLerp(Quaternion a, float factor)
		{
			return default;
		}

		public void OnLightmap(bool baking)
		{
		}
	}
}
