using System.Collections.Generic;
using UnityEngine;

namespace Gameplay.Scenes.Chest
{
	public class RendererMaterialAlphaTimeline : MonoBehaviour
	{
		[Range(0f, 1f)]
		[SerializeField]
		private float _alpha;

		[SerializeField]
		private bool _addChildrenOnStart;

		[SerializeField]
		private Renderer[] _renderers;

		private float _prevAlpha;

		private readonly Dictionary<Material, float> _materialsDict;

		private static readonly List<Material> _TMP;

		private static readonly HashSet<Renderer> _RenderersSet;

		private static readonly List<Renderer> _RenderersTmp;

		public float m_alpha
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		private void Start()
		{
		}

		private void Update()
		{
		}

		private void UpdateAlpha(float alpha)
		{
		}
	}
}
