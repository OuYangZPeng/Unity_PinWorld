using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Subtitles.RepliqueSetup
{
	public class RepliqueButtonView : MonoBehaviour
	{
		public Button m_button;

		public TextMeshProUGUI m_label;

		public Color m_selectedValidColor;

		public Color m_selectedInvalidColor;

		public Color m_normalValidColor;

		public Color m_normalInvalidColor;

		public Image m_image;

		public Image m_indicatorValid;

		public Image m_indicatorInvalid;

		public Image m_changedMark;

		public readonly Message<RepliqueButtonView> m_onClick;

		[NonSerialized]
		public int m_index;

		[NonSerialized]
		public RepliqueList m_repliqueList;

		[NonSerialized]
		public Replique m_replique;

		private bool _isValid;

		private bool _selected;

		private void Awake()
		{
		}

		private void OnClick()
		{
		}

		public void SetSelected(bool selected)
		{
		}

		public void SetValid(bool isValid)
		{
		}

		private void UpdateVisual()
		{
		}

		public void SetChanged(bool changed)
		{
		}
	}
}
