using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;

public class SpriteButton : SpriteSelectable, IPointerClickHandler, IEventSystemHandler
{
	[SerializeField]
	private UnityEvent m_onClick;

	private Transform _transform;

	private Transform _cameraTransform;

	protected override void Awake()
	{
	}

	protected override void OnEnable()
	{
	}

	private void OnBecameVisible()
	{
	}

	private void OnBecameInvisible()
	{
	}

	private void Update()
	{
	}

	private void Press()
	{
	}

	public void OnPointerClick(PointerEventData eventData)
	{
	}
}
