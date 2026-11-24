using Gameplay.Animations;
using UnityEngine;

namespace Gameplay.Scenes.Fight
{
	public class FightValveFallHandler : MonoBehaviour
	{
		[SerializeField]
		private HoverWheelAnimation _hoverWheelAnimation;

		[SerializeField]
		private Rigidbody _rigidbody;

		[SerializeField]
		private float _angleToBreak;

		private bool _broken;

		private void Update()
		{
		}
	}
}
