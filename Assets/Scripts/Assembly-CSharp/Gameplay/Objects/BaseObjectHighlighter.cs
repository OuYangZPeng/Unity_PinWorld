using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Configs;
using UnityEngine;
using Utils;

namespace Gameplay.Objects
{
	public abstract class BaseObjectHighlighter : MonoBehaviour
	{
		public class MaterialsInfo
		{
			public Material[] m_originalSharedMaterials;

			public Material[] m_clonedMaterials;
		}

		[CompilerGenerated]
		private sealed class _003CHighlight_003Ed__21 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public BaseObjectHighlighter _003C_003E4__this;

			public IReadOnlyCollection<ObjectPart> parts;

			public Vector3? waveCenter;

			private List<Material> _003Cmaterials_003E5__2;

			private float _003CmaxRadius_003E5__3;

			private float _003Ctime_003E5__4;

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
			public _003CHighlight_003Ed__21(int _003C_003E1__state)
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

		private static readonly List<Renderer> RENDERERS;

		private static readonly List<GameObject> GAME_OBJECTS;

#if PINWORLD_ENABLE_UTILS_FMOD_DEPENDENT
		private static readonly List<IBlendToWhiteTextureAnimation> BLEND_TO_WHITE_TEXTURE_ANIMATIONS;
#endif

		private static readonly List<Material> _TmpSharedMaterials;

		[SerializeField]
		private HighlightConfig _config;

		[SerializeField]
		private BaseSoundSFX _sound;

		[SerializeField]
		private GameObject[] _customRendererContainers;

		[SerializeField]
		private bool _useCustomRadius;

		[SerializeField]
		private float _customRadius;

		public readonly Message<Vector3?> m_onStartHighlight;

		private ProjectConfig _projectConfig;

		private readonly Dictionary<Renderer, MaterialsInfo> _dictionary;

		private static readonly int HIGHLIGHT_CENTER;

		private static readonly int HIGHLIGHT_RADIUS;

		private static readonly int HIGHLIGHT_COLOR;

		public HighlightConfig m_config
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		protected void StartHighlight(IReadOnlyCollection<ObjectPart> parts, ObjectPart lastPlacedObject)
		{
		}

		protected void StartHighlight(IReadOnlyCollection<ObjectPart> parts, Vector3? waveCenter = null)
		{
		}

		[IteratorStateMachine(typeof(_003CHighlight_003Ed__21))]
		private IEnumerator Highlight(IReadOnlyCollection<ObjectPart> parts, Vector3? waveCenter)
		{
			return null;
		}

		private void RevertMaterials()
		{
		}
	}
}
