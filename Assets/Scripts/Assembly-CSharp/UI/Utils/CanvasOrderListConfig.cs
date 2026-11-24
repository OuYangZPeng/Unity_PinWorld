using System;
using System.Collections.Generic;
using UnityEngine;

namespace UI.Utils
{
	[CreateAssetMenu(fileName = "CanvasOrderListConfig", menuName = "Configs/UI/CanvasOrderListConfig", order = 0)]
	public class CanvasOrderListConfig : ScriptableObject
	{
		[Serializable]
		public class CanvasOrder
		{
			[RequiredField]
			[HideInInspector]
			public CanvasOrderConfig m_canvasOrder;

			[HideInInspector]
			public int m_order;
		}

		public List<CanvasOrder> m_canvasOrders;

		public bool GetOrderForCanvas(CanvasOrderConfig canvasOrderConfig, out int order)
		{
			order = default;
			return false;
		}
	}
}
