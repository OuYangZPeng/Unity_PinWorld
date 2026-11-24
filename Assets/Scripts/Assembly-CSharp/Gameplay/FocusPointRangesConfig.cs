using UnityEngine;

namespace Gameplay
{
	[CreateAssetMenu(fileName = "FocusPointRangesConfig", menuName = "Configs/FocusPointRangesConfig", order = 0)]
	public class FocusPointRangesConfig : ScriptableObject
	{
		public FocusPointRanges m_ranges;

		private void OnValidate()
		{
		}
	}
}
