using System.Collections.Generic;
using UnityEngine;

namespace Gameplay.Objects
{
	public class CollectableObjectAnim : MonoBehaviour
	{
		public enum StartMode
		{
			StartOnEnable = 0,
			ManualStart = 1
		}

		private static readonly List<Renderer> RENDERERS;

		private static readonly List<Material> _MaterialsList;

		private readonly Dictionary<Renderer, Material[]> _dictionary;

		[SerializeField]
		private StartMode _startMode;

		private CollectableObjectGlobalConfig _config;

		private static readonly int HIGHLIGHT_COLOR;

		private static readonly int HINT_LERP;

		private Material[] _materials;

		private float _time;

		private bool _needStart;

		private void OnEnable()
		{
		}

		private void OnDestroy()
		{
		}

		public void StartHightlight()
		{
		}

		private void StartHightlight_internal()
		{
		}

		public void Cancel()
		{
		}

		private void Update()
		{
		}
	}
}
