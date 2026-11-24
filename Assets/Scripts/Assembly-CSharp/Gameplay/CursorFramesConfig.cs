using System;
using System.Collections.Generic;
using UnityEngine;

namespace Gameplay
{
	[CreateAssetMenu(fileName = "CursorFramesConfig", menuName = "Configs/CursorFramesConfig", order = 0)]
	public class CursorFramesConfig : ScriptableObject
	{
		[Serializable]
		public class CursorFramesVariant
		{
			public Vector2 m_hotspot;

			public Texture2D[] m_frames;
		}

		public List<CursorFramesVariant> m_variants;

		public CursorFramesVariant GetVariant(int index)
		{
			return null;
		}
	}
}
