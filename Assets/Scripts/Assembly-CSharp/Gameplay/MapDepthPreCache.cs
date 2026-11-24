using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Serialization;

namespace Gameplay
{
	public class MapDepthPreCache : MonoBehaviour
	{
		[SerializeField]
		private Camera _sourceCamera;

		[SerializeField]
		private Renderer _quadRenderer;

		[SerializeField]
		private List<GameObject> _hideBeforeCacheDepthAndRestore;

		[SerializeField]
		private List<GameObject> _hideAfterCacheDepth;

		[FormerlySerializedAs("_showBeforeCacheDepth")]
		[SerializeField]
		private List<GameObject> _showBeforeManualCacheDepth;

		[SerializeField]
		private List<GameObject> _showAfterCacheDepth;

		private readonly List<GameObject> _hiddenThings;

		private Texture2D _depthTexture;

		private RenderTexture previousActive;

		private Material _targetMaterial;

		private static readonly int CAMERA_DEPTH_TEXTURE;

		private static readonly int DEPTH_TEX;

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void OnDestroy()
		{
		}

		public void PreRender(ScriptableRenderContext _context, Camera _camera)
		{
		}

		private void OnRenderObject()
		{
		}

		public void PostRender(ScriptableRenderContext _context, Camera _camera)
		{
		}

		public void ManualUpdate()
		{
		}

		public bool IsUpdating()
		{
			return false;
		}
	}
}
