using UI.Components;
using UnityEngine;

namespace Gameplay.Objects
{
	[CreateAssetMenu(fileName = "CollectableObjectGlobalConfig", menuName = "Configs/CollectableObjectGlobalConfig", order = 0)]
	public class CollectableObjectGlobalConfig : ScriptableObject
	{
		public float m_timeScale;

		public AnimationCurve m_curve;

		public Color m_hintColor;

		public Material m_defaultLockedObjectInPanel;

		public LockedIconView m_lockedIconPrefab;

		public BaseSoundSFX m_defaultCollectSFX;

		public void InstallBindings()
		{
		}
	}
}
