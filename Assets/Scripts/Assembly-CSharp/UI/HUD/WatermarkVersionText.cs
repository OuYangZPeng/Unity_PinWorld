using Configs;
using TMPro;
using UnityEngine;

namespace UI.HUD
{
	[RequireComponent(typeof(TextMeshProUGUI))]
	public class WatermarkVersionText : LocalizeTextMeshPro
	{
		[SerializeField]
		private DemoBuildSettings _demoBuildSettings;

		protected override string LocalizedTextProcess(string text)
		{
			return null;
		}
	}
}
