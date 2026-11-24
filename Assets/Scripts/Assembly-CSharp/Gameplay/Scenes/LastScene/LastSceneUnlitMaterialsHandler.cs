using System.Collections.Generic;
using UnityEngine;

namespace Gameplay.Scenes.LastScene
{
	public class LastSceneUnlitMaterialsHandler : MonoBehaviour
	{
		[SerializeField]
		private Material _unlitMaterial;

		private ObjectsPanel _objectsPanel;

		private readonly List<Renderer> _renderers;

		private readonly List<Material> _materials;

		private void Start()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnObjectAdded(NestingLevelManager.ItemPair itemPair)
		{
		}

		private void UnlitItem(NestingLevelManager.ItemPair itemPair)
		{
		}
	}
}
