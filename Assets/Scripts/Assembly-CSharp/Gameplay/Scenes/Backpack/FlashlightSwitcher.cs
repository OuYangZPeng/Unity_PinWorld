using System;
using UnityEngine;

namespace Gameplay.Scenes.Backpack
{
	public class FlashlightSwitcher : MonoBehaviour
	{
		[Serializable]
		public class ObjectMaterialInfo
		{
			public Renderer m_renderer;

			[NonSerialized]
			public Material[] m_materialOff;

			public Material[] m_materialOn;
		}

		[SerializeField]
		private BaseSoundSFX _switchOnSFX;

		[SerializeField]
		private BaseSoundSFX _switchOffSFX;

		[SerializeField]
		private ObjectMaterialInfo[] _objectMaterialInfos;

		[SerializeField]
		private GameObject[] _glowObjects;

		public readonly Message<bool, bool> m_onSwitchLight;

		private bool _toggledOn;

		private bool _cached;

		private int _awakedFrame;

		private int _enabledFrame;

		private bool _switchedByUser;

		public bool m_toggledOn => false;

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void Cache()
		{
		}

		public void ToggleSwitchOnOff()
		{
		}

		public void SetSwitchOn()
		{
		}

		public void SetSwitchOff()
		{
		}

		private void SetSwitch(bool on, bool canPlaySound)
		{
		}
	}
}
