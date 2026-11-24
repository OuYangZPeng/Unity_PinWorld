using System;
using System.Collections.Generic;
using Gameplay;
using UnityEngine;
using UnityEngine.Events;

namespace Subtitles
{
	public class RepliqueEventHandler : MonoBehaviour
	{
		[Serializable]
		public class RepliqueEvent
		{
			public RepliqueReference m_replique;

			public UnityEvent m_action;

			public UnityEvent m_alreadyPlayedAction;
		}

		public RepliqueEvent[] m_repliques;

		private SubtitlesController _subtitlesController;

		private LevelProgressController _levelProgressController;

		private readonly Dictionary<string, RepliqueEvent> _repliquesDict;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnPlayReplique(Replique replique)
		{
		}
	}
}
