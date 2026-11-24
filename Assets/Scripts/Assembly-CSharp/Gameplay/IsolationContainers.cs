using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace Gameplay
{
	public class IsolationContainers : MonoBehaviour
	{
		[SerializeField]
		private bool m_disable;

		[FormerlySerializedAs("m_isolationGroups")]
		[SerializeField]
		private Transform[] _isolationGroups;

		private List<List<ObjectPart>> _groups;

		public Transform[] m_isolationGroups => null;

		public List<List<ObjectPart>> m_groups => null;

		public void Init()
		{
		}
	}
}
