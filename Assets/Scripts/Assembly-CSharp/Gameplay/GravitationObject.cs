using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Gameplay.Components;
using Gameplay.JellyJoints;
using Gameplay.Scenes;
using UnityEngine;

namespace Gameplay
{
	public class GravitationObject : LevitationOrGravitationObjectBase
	{
		public enum ShowMode
		{
			OnActivateGroup = 0,
			OnLoadScene = 1
		}

		[CompilerGenerated]
		private sealed class _003CTeleportProcess_003Ed__73 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public GravitationObject _003C_003E4__this;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CTeleportProcess_003Ed__73(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		public bool m_ignore;

		public bool m_ignoreTargetObjectPartToo;

		public ShowMode m_showMode;

		public float m_hoverSensitivity;

		[HideInInspector]
		[SerializeField]
		private bool m_assembled;

		[HideInInspector]
		[SerializeField]
		private List<CollectableObject> _collectableObjects;

		public BaseSoundSFX m_hitSFX;

		public HitSFXConfig m_hitSfxConfig;

		[NonSerialized]
		public Rigidbody m_rigidbody;

		private ObjectPartJellyRotationJointGroup _jellyRotationJointGroup;

		private ObjectsPanel _objectsPanel;

		private bool _initialized;

		private Vector3 _initialPosition;

		private Quaternion _initialRotation;

		private Vector3 _initialScale;

		private GravityCollisionPenetrationConfig _collisionPenetrationConfig;

		private CollisionPenetrationHandler _collisionPenetrationHandler;

		private NestingLevelManager.ItemPair.DraggableObjectInfo _draggableObjectInfo;

		private bool _isInside;

		private float _disableTeleportUntilTime;

		private float _insideStartTime;

		private float _insideEndTime;

		private bool _isDragging;

		private bool _teleporting;

		private bool _isVisible;

		private bool _firstCollided;

		private float _prevHitTime;

		private float _lastHitImpulse;

		private float _maxHitImpulse;

		private Vector3 _pendingHoverForce;

		private Vector3 _pendingHoverHitPoint;

		private bool _hovered;

		public override bool m_isDraggable => false;

		public override bool m_allAssembled => false;

		public List<CollectableObject> m_collectableObjects => null;

		public bool m_hasInitialPos { get; private set; }

		public Vector3 m_initialPosition => default;

		public Quaternion m_initialRotation => default;

		public override ObjectPartJellyRotationJointGroup m_jellyRotationJointGroup => null;

		public CollisionPenetrationHandler m_collisionPenetrationHandler => null;

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void Init()
		{
		}

		private void OnDisable()
		{
		}

		private void OnDestroy()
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

		public void SetInitialPosRot(Vector3 pos, Quaternion rot, Vector3 scale)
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

		public void SetDraggableObjectInfo(NestingLevelManager.ItemPair.DraggableObjectInfo draggableObjectInfo)
		{
		}

		public bool HasAnyNotCollectedObject()
		{
			return false;
		}

		public void Init(CollisionPenetrationHandler collisionPenetrationHandler, GravityCollisionPenetrationConfig collisionPenetrationConfig)
		{
		}

		private void OnBeforeFirstCollisionEnter()
		{
		}

		private void OnAfterCollisionExit()
		{
		}

		private void OnPenetrationInsideDistanceChanged(float insideDistance)
		{
		}

		private void FixedUpdate()
		{
		}

		public void OnHover(Vector3 hitPoint, Vector3 currentWorldPoint, Vector3 force)
		{
		}

		private bool IsDragging()
		{
			return false;
		}

		public void TeleportToInitial()
		{
		}

		public void TeleportToInitialImmediate()
		{
		}

		[IteratorStateMachine(typeof(_003CTeleportProcess_003Ed__73))]
		private IEnumerator TeleportProcess()
		{
			return null;
		}

		public void SetDragging(bool value)
		{
		}

		private void OnAnyCollisionEnter(Collision collision)
		{
		}
	}
}
