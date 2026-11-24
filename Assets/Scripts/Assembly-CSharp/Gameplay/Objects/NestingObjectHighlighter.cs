using System.Collections.Generic;
using UnityEngine;

namespace Gameplay.Objects
{
	public class NestingObjectHighlighter : MonoBehaviour
	{
		private static readonly List<Renderer> RENDERERS;

		[SerializeField]
		private HighlightConfig _config;

		private readonly Dictionary<Renderer, Material[]> _dictionary;

		private static readonly int HIGHLIGHT_CENTER;

		private static readonly int HIGHLIGHT_RADIUS;

		private static readonly int HIGHLIGHT_COLOR;

		private float _time;

		private float _maxRadius;

		private readonly List<Material> _materials;

		private bool _enabled;

		public HighlightConfig m_config => null;
	}
}
