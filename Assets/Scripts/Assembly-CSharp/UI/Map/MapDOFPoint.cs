using UnityEngine;

namespace UI.Map
{
	public class MapDOFPoint : MonoBehaviour
	{
		[Range(0f, 15f)]
		public float blurStrength;

		[Min(0f)]
		public float blurSpread;

		[Min(0f)]
		public float safeZoneScreenRadius;
	}
}
