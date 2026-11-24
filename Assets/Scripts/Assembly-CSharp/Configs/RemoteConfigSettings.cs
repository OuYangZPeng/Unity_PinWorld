using System;
using UnityEngine;
using UnityEngine.Serialization;

namespace Configs
{
	[CreateAssetMenu(fileName = "RemoteConfigSettings", menuName = "Project/RemoteConfigSettings")]
	public class RemoteConfigSettings : ScriptableObject
	{
		[Serializable]
		public class Settings
		{
			[FormerlySerializedAs("m_websiteURL")]
			public string websiteURL;

			[FormerlySerializedAs("m_websiteLabel")]
			public string websiteLabel;

			[FormerlySerializedAs("m_twitterURL")]
			public string twitterURL;

			[FormerlySerializedAs("m_twitterLabel")]
			public string twitterLabel;

			[FormerlySerializedAs("m_instagramURL")]
			public string instagramURL;

			[FormerlySerializedAs("m_instagramLabel")]
			public string instagramLabel;

			[FormerlySerializedAs("m_mailAddress")]
			[FormerlySerializedAs("m_mailAdress")]
			public string mailAddress;

			[FormerlySerializedAs("m_mailLabel")]
			public string mailLabel;

			public bool autoOpenGoogleForm;

			public string googleFormUrl;
		}

		[Tooltip("Working only unity editor")]
		[FormerlySerializedAs("_useDefauiltSettings")]
		[SerializeField]
		private bool _useDefaultSettings;

		[SerializeField]
		private Settings _defaultSettings;

		private static RemoteConfigSettings _instance;

		public bool useDefaultSettings => false;

		public Settings defaultSettings => null;

		public static RemoteConfigSettings instance => null;
	}
}
