using System;
using Configs;
using UnityEngine;

namespace Gameplay.Components
{
	public class DeactivateIf : MonoBehaviour
	{
		[Flags]
		public enum Condition
		{
			None = 0,
			Editor = 1,
			Build = 2,
			Demo = 4,
			DemoBuild = 8,
			DemoEditor = 0x10,
			BuildForProduction = 0x20,
			SteamworksEnabled = 0x40,
			SteamworksDisabled = 0x80,
			BUILD_FOR_STEAM = 0x100,
			EnabledCheats = 0x200,
			DisabledCheats = 0x400
		}

		[SerializeField]
		private Condition _deactivateOnAnyCondition;

		private DemoBuildSettings _buildSettings;

		private void Awake()
		{
		}
	}
}
