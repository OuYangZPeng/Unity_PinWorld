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
		private ObjectMaterialInfo[] _objectMaterialInfos;

		[SerializeField]
		private GameObject[] _glowObjects;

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
