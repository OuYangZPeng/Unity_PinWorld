using UnityEngine;
using UnityEngine.Serialization;

namespace Gameplay
{
	public class GroupObjectsContainer : MonoBehaviour
	{
		[FormerlySerializedAs("_transforms")]
		public Transform[] m_transforms;

		private bool _initialized;

		public void Init()
		{
		}
	}
}
