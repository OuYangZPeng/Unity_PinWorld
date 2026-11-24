using System;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Components
{
	public class ExtendedButton : Button
	{
		[Serializable]
		public class SeparatedGraphicColorInfo
		{
			public Graphic m_graphic;

			public ColorBlock m_colors;

			private static ColorBlock _DefaultColorBlock;

			static SeparatedGraphicColorInfo()
			{
			}
		}

		[Serializable]
		public class AdditionalGraphicsInfo
		{
			public bool m_separateGraphics;

			public SeparatedGraphicColorInfo[] m_separatedAdditionalGraphics;

			public Graphic[] m_additionalGraphics;
		}

		public BaseSoundSFX m_gamepadSelectionSFX;

		public AdditionalGraphicsInfo m_additionalGraphics;

		protected override void DoStateTransition(SelectionState state, bool instant)
		{
		}

		protected override void InstantClearState()
		{
		}

		private void StartColorTween(Graphic graphic, Color targetColor, bool instant)
		{
		}

		public override Selectable FindSelectableOnUp()
		{
			return null;
		}

		public override Selectable FindSelectableOnDown()
		{
			return null;
		}

		public override Selectable FindSelectableOnLeft()
		{
			return null;
		}

		public override Selectable FindSelectableOnRight()
		{
			return null;
		}
	}
}
