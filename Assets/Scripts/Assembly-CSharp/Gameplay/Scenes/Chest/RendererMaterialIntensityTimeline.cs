using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Gameplay.Scenes.Chest
{
	public class RendererMaterialIntensityTimeline : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CStart_003Ed__49 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public RendererMaterialIntensityTimeline _003C_003E4__this;

			private int _003CdelayFrameCount_003E5__2;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CStart_003Ed__49(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		[Range(0f, 1f)]
		[SerializeField]
		private float _affectPower;

		[Range(0f, 1f)]
		[SerializeField]
		private float _lightmapIntensity;

		[Range(0f, 1f)]
		[SerializeField]
		private float _emissionIntensity;

		[Range(0f, 1f)]
		[SerializeField]
		private float _environmentSpecularIntensity;

		[Range(0f, 3f)]
		[SerializeField]
		private float _additionalSpecularIntensity;

		[Range(0f, 3f)]
		[SerializeField]
		private float _additionalSpecularSmoothnessMultiplier;

		[Range(0f, 1f)]
		[SerializeField]
		private float _colorIntensity;

		[SerializeField]
		private bool _addChildrenOnStart;

		[SerializeField]
		private int _delayFrameCount;

		[SerializeField]
		private Renderer[] _renderers;

		private float _prevLightmapIntensity;

		private float _prevEmissionIntensity;

		private float _prevEnvironmentSpecularIntensity;

		private float _prevAdditionalSpecularIntensity;

		private float _prevAdditionalSpecularSmoothnessMultiplier;

		private float _prevColorIntensity;

		private readonly Dictionary<Material, float> _lightmapIntensityDict;

		private readonly Dictionary<Material, Color> _emissionIntensityDict;

		private readonly Dictionary<Material, float> _environmentSpecularIntensityDict;

		private readonly Dictionary<Material, float> _additionalSpecularIntensityDict;

		private readonly Dictionary<Material, float> _additionalSpecularSmoothnessMultiplierDict;

		private readonly Dictionary<Material, Color> _colorIntensityDict;

		private readonly Dictionary<Renderer, Material[]> _sharedMaterials;

		private static readonly List<Material> _TMP_MATERIALS;

		private static readonly int LIGHTMAP_INTENSITY;

		private static readonly int EMISSION_COLOR;

		private static readonly int ENVIRONMENT_SPECULAR_INTENSITY;

		private static readonly int ADDITIONAL_SPECULAR_INTENSITY;

		private static readonly int ADDITIONAL_SPECULAR_SMOOTHNESS_MULTIPLIER;

		private static readonly int COLOR;

		private static readonly HashSet<Renderer> _RenderersSet;

		private static readonly List<Renderer> _RenderersTmp;

		private bool _initialized;

		private bool _disabled;

		public float m_lightmapIntensity
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float m_emissionIntensity
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float m_environmentSpecularIntensity
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float m_additionalSpecularIntensity
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float m_additionalSpecularSmoothnessMultiplier
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		[IteratorStateMachine(typeof(_003CStart_003Ed__49))]
		private IEnumerator Start()
		{
			return null;
		}

		private void Init()
		{
		}

		private void Update()
		{
		}

		private void UpdateLightmapIntensity(float intensity)
		{
		}

		private void UpdateEmissionIntensity(float intensity)
		{
		}

		private void UpdateEnvironmentSpecularIntensity(float intensity)
		{
		}

		private void UpdateAdditionalSpecularIntensity(float intensity)
		{
		}

		private void UpdateAdditionalSpecularSmoothnessMultiplier(float intensity)
		{
		}

		private void UpdateColorIntensity(float intensity)
		{
		}

		public void RevertAndDisable()
		{
		}
	}
}
