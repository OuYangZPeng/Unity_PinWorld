using GameInput;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

namespace UI.HUD.PhotoMode
{
	public class PhotoModeTutorialView : BaseScreenView
	{
		private const string CHANNEL_KEY = "PhotoModeController";

		[RequiredField]
		[SerializeField]
		private VideoPlayer _videoPlayer;

		[RequiredField]
		[SerializeField]
		private RawImage _videoImage;

		[RequiredField]
		[SerializeField]
		private CanvasGroup _canvasGroup;

		[SerializeField]
		private float _delayToEnableClose;

		private GameCameraController _gameCameraController;

		private RenderTexture _rt;

		private bool _activeMapChanged;

		private bool _errorOnPlayVideo;

		private float _timeToAllowClose;

		protected override bool m_autoActivateMenuInput => false;

		public override bool m_autoDisableCamera => false;

		protected override void Awake()
		{
		}

		protected override void OnDestroy()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		public void Show(bool manualOpen)
		{
		}

		public void HideClick()
		{
		}

		private void VideoPlayerOnStarted(VideoPlayer source)
		{
		}

		private void VideoPlayerOnError(VideoPlayer source, string message)
		{
		}

		public override void OnFocus(bool focus, IScreen nextScreen)
		{
		}

		protected override bool CheckBackPressed(InputController inputController)
		{
			return false;
		}

		public override bool CanTogglePause()
		{
			return false;
		}
	}
}
