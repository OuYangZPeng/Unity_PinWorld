using UnityEngine;

namespace UI.Components
{
	[SharedColorParameter]
	[CreateAssetMenu(fileName = "SharedColorConfig", menuName = "Configs/UI/SharedColorConfig", order = 0)]
	public class SharedColorConfig : ScriptableObject
	{
		public Color m_color;
	}
}
