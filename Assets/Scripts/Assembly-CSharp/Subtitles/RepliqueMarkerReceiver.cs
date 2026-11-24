using UnityEngine;
using UnityEngine.Playables;

namespace Subtitles
{
	public class RepliqueMarkerReceiver : MonoBehaviour, INotificationReceiver
	{

		private SubtitlesController _subtitlesController;

		public void OnNotify(Playable origin, INotification notification, object context)
		{
		}
	}
}
