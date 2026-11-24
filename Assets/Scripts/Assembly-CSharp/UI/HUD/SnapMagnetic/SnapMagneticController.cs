using System.Collections.Generic;
using Configs;
using UnityEngine;

namespace UI.HUD.SnapMagnetic
{
	public class SnapMagneticController : BaseSnapMagneticController
	{
		private readonly SnapMagneticSettings _autoSnapSettings;

		private readonly ProjectConfig _projectConfig;

		private Vector3 _autoPlaceStartPos;

		private float _autoPlaceCheckStartTime;

		private float _maxMouseSpeedPX;

		private Vector2 _prevMousePos;

		private readonly Queue<Vector2> _speedQueue;

		private readonly Queue<Vector2> _speedQueue2;

		private double _smoothSpeed;

		private double _smoothSpeed2;

		public SnapMagneticController(SnapMagneticSettings snapMagneticSettings, ProjectConfig projectConfig)
		{
		}

		public override void OnStartDrag(Transform t)
		{
		}

		public override float GetSmoothLerpCoef()
		{
			return 0f;
		}

		public override void Update(Vector3 containerPosition, Vector3 position, Vector3 targetBoundsCenter, float autoSnapRadius, int autoDragIndex, int autoSnapIndex, out float snapWeight, out Vector3 newPosition)
		{
			snapWeight = default;
			newPosition = default;
		}

		private float UpdateMouseSmoothSpeed()
		{
			return 0f;
		}
	}
}
