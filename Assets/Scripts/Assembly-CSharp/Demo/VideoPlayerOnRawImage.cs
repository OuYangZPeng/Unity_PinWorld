using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

namespace Demo
{
	[RequireComponent(typeof(VideoPlayer))]
	public class VideoPlayerOnRawImage : MonoBehaviour
	{
		[SerializeField]
		private RawImage _rawImage;

		private VideoPlayer _videoPlayer;

		private void Awake()
		{
		}
	}
}
