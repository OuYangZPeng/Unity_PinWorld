using System.Collections.Generic;
using UnityEngine;

namespace Gameplay.Animations
{
	[RequireComponent(typeof(Renderer))]
	public class MaterialColorAnimation : MonoBehaviour
	{
		[Min(0f)]
		[SerializeField]
		private int _materialIndex;

		[SerializeField]
		private bool _animateColor;

		[ColorUsage(true, true)]
		[SerializeField]
		private Color _startColor;

		[ColorUsage(true, true)]
		[SerializeField]
		private Color _targetColor;

		[SerializeField]
		private bool _animateEmission;

		[ColorUsage(false, true)]
		[SerializeField]
		private Color _startEmissionColor;

		[ColorUsage(false, true)]
		[SerializeField]
		private Color _targetEmissionColor;

		[SerializeField]
		private float _animSpeed;

		[SerializeField]
		private AnimationCurve _curve;

		private float _currentTime;

		private Material _material;

		private static readonly List<Material> _Materials;

		private static readonly int BASE_COLOR;

		private static readonly int EMISSION_COLOR;

		private void Start()
		{
		}

		private void Init()
		{
		}

		public void ForceUpdate()
		{
		}

		private void Update()
		{
		}
	}
}
