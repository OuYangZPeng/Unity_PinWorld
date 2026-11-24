using Common.Data;
using Configs;
using UnityEngine;

namespace UI.HUD.BonusContentScreen
{
	[DisallowMultipleComponent]
	public class BenSkinApply : BaseSkinApply
	{
		protected override HandledProperty<int> m_property => null;

		protected override BonusContentConfig.SkinInfo[] GetSkinInfos()
		{
			return null;
		}
	}
}
