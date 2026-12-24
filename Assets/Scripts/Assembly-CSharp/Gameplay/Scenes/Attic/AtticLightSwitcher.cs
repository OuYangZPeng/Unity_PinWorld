using System;
using Systems;
using UnityEngine;
using UnityEngine.Serialization;
using Utils;

namespace Gameplay.Scenes.Attic
{
#if PINWORLD_ENABLE_UTILS_FMOD_DEPENDENT
	public class AtticLightSwitcher : MonoBehaviour, IPrebakeHandler, ISerializationCallbackReceiver
#else
	public class AtticLightSwitcher : MonoBehaviour, ISerializationCallbackReceiver
#endif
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

		[FormerlySerializedAs("_switchSFX")]
		[SerializeField]
		private BaseSoundSFX _switchOffSFX;

		[SerializeField]
		private ObjectMaterialInfo[] _objectMaterialInfos = Array.Empty<ObjectMaterialInfo>();

		[SerializeField]
		private GameObject[] _glowObjects = Array.Empty<GameObject>();

		[Disable]
		[SerializeField]
		private OriginalObjectRef<AtticLightSwitcher>.Type _originalObjectRef;

		public readonly Message<bool, bool> m_onSwitchLights;

		private bool _toggledOn;

		private bool _cached;

		private int _awakedFrame;

		private int _enabledFrame;

		private bool _switchedByUser;

		public AtticLightSwitcher m_originalObject => null;

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void Cache()
		{
			if (_cached)
				return;

			foreach (var info in _objectMaterialInfos)
			{
				if (info.m_renderer != null)
					info.m_materialOff = info.m_renderer.sharedMaterials;
			}
			_cached = true;
		}

		public void SetSwitchOn()
		{
			SetSwitch(true);
		}

		public void SetSwitchOff()
		{
			SetSwitch(false);
		}

		private void SetSwitch(bool on)
		{
			Cache();
			foreach (var info in _objectMaterialInfos)
			{
				if (info.m_renderer != null && (!on || (info.m_materialOn != null && info.m_materialOn.Length > 0)))
					info.m_renderer.sharedMaterials = on ? info.m_materialOn : info.m_materialOff;
			}
			foreach (var glow in _glowObjects)
			{
				if (glow != null)
					glow.SetActive(on);
			}
		}

		public void OnPrebake()
		{
		}

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}
	}
}
