using System;
using System.Collections.Generic;
using UnityEngine;

namespace Gameplay.Objects
{
	public class HintObject : MonoBehaviour
	{
		private static readonly List<Renderer> RENDERERS;

		private readonly Dictionary<Renderer, Material[]> _dictionary;

		[NonSerialized]
		public bool m_isDraggableObject;

		[NonSerialized]
		public HintConfig m_customHintConfig;

		private HintConfig _config;

		private static readonly List<Material> _MaterialsList;

		private static readonly List<Material> _RendererMaterialsList;

		private static readonly int HIGHLIGHT_COLOR;

		private static readonly int HINT_LERP;

		private Material[] _materials;

		private float _time;

		private float _phase;

		private bool _startByTutorial;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		public void ManualActivate()
		{
		}

		public void ManualActivateByTutorial()
		{
		}

		private void StartHighlight(bool startByTutorial = false)
		{
		}

		public void Cancel()
		{
		}

		private void Highlight()
		{
		}

		private void Update()
		{
		}
	}
}
