using UnityEngine;
using UnityEngine.EventSystems;

namespace Gameplay.Objects
{
	public abstract class BaseButton3d : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler, IPointerClickHandler
	{
		[SerializeField]
		protected Renderer[] _hoverRenrerers;

		[SerializeField]
		protected Material _normalMat;

		[SerializeField]
		protected Material _hoverMat;

		[SerializeField]
		protected Material _downMat;

		protected bool _isDowned;

		private void OnEnable()
		{
		}

		public void OnPointerEnter(PointerEventData eventData)
		{
		}

		public void OnPointerExit(PointerEventData eventData)
		{
		}

		public void OnPointerDown(PointerEventData eventData)
		{
		}

		public void OnPointerUp(PointerEventData eventData)
		{
		}

		private void SetMaterial(Material mat)
		{
		}

		public abstract void OnPointerClick(PointerEventData eventData);

		private void CollectAllChildRenderers()
		{
		}
	}
}
