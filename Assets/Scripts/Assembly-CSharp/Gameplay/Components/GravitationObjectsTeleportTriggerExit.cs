using System.Collections.Generic;
using UnityEngine;

namespace Gameplay.Components
{
	public class GravitationObjectsTeleportTriggerExit : MonoBehaviour
	{
		[SerializeField]
		private List<GravitationObject> _allowedGravitationObjects;

		private readonly Dictionary<GravitationObject, int> _colliders;

		private void OnTriggerEnter(Collider other)
		{
		}

		private void OnTriggerExit(Collider other)
		{
		}
	}
}
