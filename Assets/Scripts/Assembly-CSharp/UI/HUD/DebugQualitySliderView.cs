using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace UI.HUD
{
	public class DebugQualitySliderView : MonoBehaviour
	{
		[SerializeField]
		private Slider _slider;

		[SerializeField]
		private Text _countLabel;

		private ObjectPlacementController _objectPlacementController;

		private readonly List<Renderer> _objects;

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void OnValueChanged(float value)
		{
		}
	}
}
