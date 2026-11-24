using Common;
using UnityEngine;

namespace UI.Components
{
	public class ScaleByPlatform : MonoBehaviour
	{
		public float m_scaleDefault;

		public float m_scaleOnSwitch1;

		public float m_scaleOnSwitch2;

		public float m_scaleOnPS;

		public float m_scaleOnXbox;

		public float m_scaleOnSteamDeck;

		public float m_scaleOnSteamBigPicture;

		private readonly CompositeMessagesDynamic _compositeMessages;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private void CalcScale()
		{
		}

		private void OnSteamInitialized()
		{
		}
	}
}
