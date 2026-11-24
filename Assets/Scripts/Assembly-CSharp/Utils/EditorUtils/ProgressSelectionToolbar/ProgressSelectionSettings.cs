using System;
using System.Collections.Generic;
using UnityEngine;

namespace Utils.EditorUtils.ProgressSelectionToolbar
{
	[PreferBinarySerialization]
	[CreateAssetMenu(fileName = "ProgressSelectionSettings", menuName = "Editor/ProgressSelectionSettings", order = 0)]
	public class ProgressSelectionSettings : ScriptableObject
	{
		[Serializable]
		public class ProgressesInfo
		{
			public string m_name;

			public byte[] m_progressData;
		}

		public static readonly Message m_onDataUpdated;

		public List<ProgressesInfo> m_cachedProgresses;

		[SerializeField]
		private int _currentProgressIndex;

		public string m_lastSavedName;

		public int m_currentProgressIndex => 0;
	}
}
