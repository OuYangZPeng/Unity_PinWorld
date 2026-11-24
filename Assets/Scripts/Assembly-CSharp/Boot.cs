using System;
using Configs;

public class Boot : IInitializable
{
	[Serializable]
	public class Settings
	{
		public float m_maximumDeltaTime;
	}

	private Settings _settings;

	private DemoBuildSettings _demoBuildSettings;

	public void Initialize()
	{
	}

	private void CreateDemoWatermark()
	{
	}
}
