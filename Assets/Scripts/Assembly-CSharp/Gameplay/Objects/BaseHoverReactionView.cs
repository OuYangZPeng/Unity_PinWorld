using UnityEngine;

namespace Gameplay.Objects
{
	public abstract class BaseHoverReactionView : MonoBehaviour
	{
		public HoverReactionController.Settings m_settings;

		public readonly Message m_onShow;

		private bool _showed;

		private Transform _cameraTransform;

		public bool m_showed => false;

		protected Transform m_cameraTransform => null;

		private void Awake()
		{
		}

		public void Show()
		{
		}

		public void Hide()
		{
		}

		protected abstract void OnShowed();
	}
}
