using UnityEngine;

namespace DebugUtils
{
	public class TransparentScreenshotCapture : MonoBehaviour
	{
		[Header("Camera")]
		[SerializeField]
		private Camera _camera;

		[Range(1f, 2f)]
		[SerializeField]
		private float _renderScale;

		[Tooltip("Можно указать абсолютный путь или относительный путь от папки проекта.")]
		[SerializeField]
		private string _filePath;

		public void Capture()
		{
		}

		private void CaptureTransparentPng(Camera cam, string path, int width, int height)
		{
		}

		public static void CopyAlpha(Texture2D sourceAlpha, Texture2D target)
		{
		}

		private string GetFullPath(string path)
		{
			return null;
		}
	}
}
