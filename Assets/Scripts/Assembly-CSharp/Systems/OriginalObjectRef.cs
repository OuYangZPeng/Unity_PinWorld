using System;
using UnityEngine;

namespace Systems
{
	[Serializable]
	public class OriginalObjectRef<T> where T : Component
	{
		[Serializable]
		public class Type : OriginalObjectRef<T>
		{
		}

		[Disable]
		[SerializeField]
		private int _originalObjectId;

		private T _originalObject;

		public T m_originalObject => null;

		public void OnPrebake(T self)
		{
		}

		public void OnBeforeSerialize(T self)
		{
		}

		public void OnAfterDeserialize(T self)
		{
		}
	}
}
