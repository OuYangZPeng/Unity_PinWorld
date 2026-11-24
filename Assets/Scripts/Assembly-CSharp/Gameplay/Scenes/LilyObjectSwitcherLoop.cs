using Gameplay.Objects;
using UnityEngine;

namespace Gameplay.Scenes
{
	public class LilyObjectSwitcherLoop : MonoBehaviour
	{
		[SerializeField]
		private AnimationOnBezierCurve _animationOnBezierCurve;

		[SerializeField]
		private GameObject[] _objects;

		private int _currentIndex;

		private void Start()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnAnimLoopReached()
		{
		}

		private void SetIndex(int currentIndex)
		{
		}
	}
}
