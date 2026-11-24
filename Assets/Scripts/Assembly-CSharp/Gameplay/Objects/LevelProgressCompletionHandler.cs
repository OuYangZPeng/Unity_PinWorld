using UnityEngine;
using UnityEngine.Events;

namespace Gameplay.Objects
{
	public class LevelProgressCompletionHandler : MonoBehaviour
	{
		[Range(0f, 1f)]
		[SerializeField]
		private float _progress;

		[SerializeField]
		private UnityEvent _onProgressReachedAtStart;

		[SerializeField]
		private UnityEvent _onProgressReached;

		private LevelCompletionHandler _levelCompletionHandler;

		private bool _eventInvoked;

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void OnCurrentProgressChanged(float progress)
		{
		}
	}
}
