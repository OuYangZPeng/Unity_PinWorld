using System;
using UnityEngine;

namespace UI.HUD.SnapMagnetic
{
	public abstract class BaseSnapMagneticController : IDisposable
	{
		public virtual void Dispose()
		{
		}

		public virtual void OnStartDrag(Transform t)
		{
		}

		public abstract void Update(Vector3 containerPosition, Vector3 position, Vector3 targetBoundsCenter, float autoSnapRadius, int autoDragIndex, int autoSnapIndex, out float snapWeight, out Vector3 newPosition);

		public abstract float GetSmoothLerpCoef();
	}
}
