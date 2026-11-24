using UnityEngine;

namespace UI.Utils
{
	[RequireComponent(typeof(RectTransform))]
	public class RectTransformsSync : MonoBehaviour
	{
		[SerializeField]
		private RectTransformHandler _targetRectTransformHandler;

		[SerializeField]
		private bool _differentParents;

		[SerializeField]
		private bool _syncOnUpdate;

		private RectTransform _transform;

		private RectTransform _target;

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void OnRectTransformChanged()
		{
		}

		private void Update()
		{
		}
	}
}
