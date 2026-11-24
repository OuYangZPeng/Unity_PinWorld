using System.Collections.Generic;
using UnityEngine;

namespace Gameplay
{
	public class FocusPointsHull
	{
		public enum HullResultType
		{
			Inside = 0,
			Raycasted = 1,
			RayOutside = 2
		}

		private readonly List<Vector3> _points;

		private readonly List<int> _triangles;

		private static readonly Vector3[] _ClosestPoints;

		public List<Vector3> m_points => null;

		public List<int> m_triangles => null;

		public void CreateFromPoints(List<Vector3> points)
		{
		}

		public float ClosestPoint(Vector3 point, out Vector3 closestPoint)
		{
			closestPoint = default;
			return 0f;
		}

		public float ClosestPoint(Vector3 cameraPosition, Vector3 center, out Vector3 closestPoint, out HullResultType resultType)
		{
			closestPoint = default;
			resultType = default;
			return 0f;
		}

		private void ClosestPointOnHullToRay(Vector3 rayOrigin, Vector3 rayDir, out Vector3 closestPoint)
		{
			closestPoint = default;
		}

		private static Vector3 ClosestPointOnTriangleToRay(Vector3 rayOrigin, Vector3 rayDir, Vector3 a, Vector3 b, Vector3 c)
		{
			return default;
		}

		public static Vector3 ClosestPointOnRayToPoint(Vector3 rayOrigin, Vector3 rayDir, Vector3 point)
		{
			return default;
		}

		private static bool RayIntersectsTriangle(Vector3 origin, Vector3 dir, Vector3 a, Vector3 b, Vector3 c, out Vector3 intersection)
		{
			intersection = default;
			return false;
		}

		private static Vector3 ClosestPointOnRayToSegment(Vector3 rayOrigin, Vector3 rayDir, Vector3 segStart, Vector3 segEnd)
		{
			return default;
		}

		private static float SqrDistancePointToRay(Vector3 point, Vector3 rayOrigin, Vector3 rayDir)
		{
			return 0f;
		}

		private static float DistancePointToRay0(Vector3 point, Vector3 rayOrigin, Vector3 rayDir)
		{
			return 0f;
		}

		private float DistanceToConvexHullSurface(Vector3 point, out Vector3 closestPoint)
		{
			closestPoint = default;
			return 0f;
		}

		public static Vector3 ClosestPointOnPlane(Vector3 point, Vector3 a, Vector3 b, Vector3 c)
		{
			return default;
		}

		public static float DistanceToPlane(Vector3 point, Vector3 a, Vector3 b, Vector3 c)
		{
			return 0f;
		}

		private static float DistancePointToTriangle(Vector3 p, Vector3 a, Vector3 b, Vector3 c)
		{
			return 0f;
		}

		private static Vector3 ClosestPointOnTriangle(Vector3 point, Vector3 a, Vector3 b, Vector3 c)
		{
			return default;
		}

		public static Vector3 ClosestPointOnSegment(Vector3 point, Vector3 segmentStart, Vector3 segmentEnd)
		{
			return default;
		}

		public static float SqrDistanceRayTriangle(Vector3 rayOrigin, Vector3 rayDir, Vector3 a, Vector3 b, Vector3 c, out float outRayT, out Vector3 outRayPoint, out Vector3 outTriPoint)
		{
			outRayT = default;
			outRayPoint = default;
			outTriPoint = default;
			return 0f;
		}

		private static Vector3 ClosestPointOnTriangle0(Vector3 p, Vector3 a, Vector3 b, Vector3 c)
		{
			return default;
		}

		private static float ClosestPointsRaySegment(Vector3 o, Vector3 rayDir, Vector3 s0, Vector3 s1, out float tRay, out float tSeg, out Vector3 pRay, out Vector3 pSeg)
		{
			tRay = default;
			tSeg = default;
			pRay = default;
			pSeg = default;
			return 0f;
		}
	}
}
