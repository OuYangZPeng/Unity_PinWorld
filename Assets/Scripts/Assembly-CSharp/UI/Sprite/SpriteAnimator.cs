using UnityEngine;
using UnityEngine.UI;
using Utilities.Math;

namespace UI.Sprite
{
	public class SpriteAnimator : MonoBehaviour, ISpriteAnimator
	{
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

		private LiquidImage _liquidImage;

		private int _currentFrame;

		private ShuffledArray<UnityEngine.Sprite> _randomShuffler;

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		public void OnFrameSwitch()
		{
		}

		private void OnValidate()
		{
		}
	}
}
