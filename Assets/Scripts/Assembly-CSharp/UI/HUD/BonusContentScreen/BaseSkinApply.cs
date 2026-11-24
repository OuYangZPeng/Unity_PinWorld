using System.Collections.Generic;
using Common.Data;
using Configs;
using Gameplay.ObjectsLoaders;
using UnityEngine;

namespace UI.HUD.BonusContentScreen
{
	[RequireComponent(typeof(Renderer))]
	public abstract class BaseSkinApply : BasePostLoadStateHandler
	{
		[SerializeField]
		protected BonusContentConfig _bonusContentConfig;

		private DemoBuildSettings _demoBuildSettings;

		private bool _initialized;

		private static readonly List<Material> SHARED_MATERIALS;

		protected abstract HandledProperty<int> m_property { get; }

		private void Awake()
		{
		}

		public override void OnPostLoadState()
		{
		}

		private void Init()
		{
		}

		protected abstract BonusContentConfig.SkinInfo[] GetSkinInfos();
	}
}
