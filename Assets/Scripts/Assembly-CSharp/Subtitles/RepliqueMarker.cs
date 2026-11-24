using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Subtitles
{
	[Serializable]
	[CustomStyle("TimelineMarkerReplique")]
	public class RepliqueMarker : Marker, INotification, INotificationOptionProvider
	{
		public enum PlayMode
		{
			CancelCurrentAndPlay = 0,
			PlayAfterCurrent = 1,
			AddToQueue = 2
		}

		[SerializeField]
		private RepliqueReference _replique;

		[SerializeField]
		private PlayMode _playMode;

		[SerializeField]
		private bool _retroactive;

		[SerializeField]
		private bool _emitOnce;

		public RepliqueReference m_replique => default;

		public PlayMode m_playMode => PlayMode.CancelCurrentAndPlay;

		public PropertyName id => default;

		public NotificationFlags flags => (NotificationFlags)0;
	}
}
