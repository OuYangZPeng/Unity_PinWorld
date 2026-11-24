using System.Collections.Generic;
using Gameplay.Objects;
using UnityEngine;
using Utilities.Math;

namespace Gameplay.Placing
{
	public class TapEffectBehaviour : MonoBehaviour
	{
		[SerializeField]
		private LineAnimator[] _lineAnimators;

		[SerializeField]
		private BaseSoundSFX _tapSound;

		[SerializeField]
		private float _offsetOfSurface;

		private readonly List<LineAnimator> _tmpLineAnimators;

		private readonly RandomShuffler _randomShuffler;

		private void Awake()
		{
		}

		public void ShowTapEffect(Vector3 pos, Vector3 surfaceNormal, Vector3 dirToCamera, Vector3 upVector, float scale)
		{
		}

		private void OnLineAnimatorComplete(LineAnimator lineAnimator)
		{
		}
	}
}
