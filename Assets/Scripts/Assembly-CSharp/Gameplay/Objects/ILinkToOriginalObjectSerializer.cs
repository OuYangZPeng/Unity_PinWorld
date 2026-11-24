using System;
using UnityEngine;

namespace Gameplay.Objects
{
	[Obsolete]
	public interface ILinkToOriginalObjectSerializer<T> : ISerializationCallbackReceiver where T : UnityEngine.Object
	{
		T m_originalObject { get; set; }

		int m_originalObjectId { get; set; }

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
		}
	}
}
