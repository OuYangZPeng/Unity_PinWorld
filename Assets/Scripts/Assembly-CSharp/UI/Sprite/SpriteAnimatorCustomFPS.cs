using UnityEngine;
using UnityEngine.UI;
using Utilities.Math;

namespace UI.Sprite
{
	public class SpriteAnimatorCustomFPS : MonoBehaviour, ISpriteAnimator
	{
		[Range(1f, 100f)]
		[SerializeField]
		private int _fps;

		[SerializeField]
		private bool _syncWithSpriteAnimatorUpdater;

		[Min(0f)]
		[SerializeField]
		private int _startFrame;

		[SerializeField]
		private bool _randomize;

		[SerializeField]
		private UnityEngine.Sprite[] _frames;

		private SpriteAnimatorUpdater _spriteAnimatorUpdater;

		private Image _image;

		private SpriteRenderer _spriteRenderer;

		private int _currentFrame;

		private ShuffledArray<UnityEngine.Sprite> _randomShuffler;

		private double _nextSwitchTime;

		private bool _registered;

		public int m_fps
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void Update()
		{
		}

		public void OnFrameSwitch()
		{
		}

		private void OnValidate()
		{
		}

		public void SetFrames(UnityEngine.Sprite[] frames)
		{
		}
	}
}
