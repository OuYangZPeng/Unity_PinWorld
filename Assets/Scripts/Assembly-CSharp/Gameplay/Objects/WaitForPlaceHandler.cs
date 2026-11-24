using System;
using Common;
using UnityEngine;

namespace Gameplay.Objects
{
	[Serializable]
	public class WaitForPlaceHandler : IDisposable
	{
		[SerializeField]
		private Transform _waitForPlaceObjectContainer;

		[SerializeField]
		private ObjectPart[] _customObjectsForWaitPlace;

		[HideInInspector]
		[SerializeField]
		private ObjectPart[] _waitForPlaceObjects;

		public readonly Message m_onAllPlaced;

		private bool _allPlaced;

		private readonly CompositeMessagesDynamic _compositeMessages;

		private bool _initialized;

		public Transform m_waitForPlaceObjectContainer
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public ObjectPart[] m_customObjectsForWaitPlace => null;

		public bool m_allPlaced => false;

		public bool m_isInPanel { get; private set; }

		public void Init()
		{
		}

		public void Dispose()
		{
		}

		private void OnObjectPlace(ObjectPart part, bool playWithSoundAndAnim)
		{
		}

		private bool CheckAllPlaced()
		{
			return false;
		}

		public void OnPrebake(Component self, Transform transform)
		{
		}
	}
}
