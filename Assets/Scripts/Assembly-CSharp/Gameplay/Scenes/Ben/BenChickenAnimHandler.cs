using UnityEngine;

namespace Gameplay.Scenes.Ben
{
	public class BenChickenAnimHandler : MonoBehaviour
	{
		private static readonly int PLACE;

		[SerializeField]
		private ObjectPart _waitForPlace;

		[SerializeField]
		private Animator _animator;

		[SerializeField]
		private float _delayToAutoTrigger;

		private float _timeToAutoTrigger;

		private void Awake()
		{
		}

		public void OnHover()
		{
		}

		public void OnClick()
		{
		}

		private void OnHoverOrClick()
		{
		}

		private void Update()
		{
		}
	}
}
