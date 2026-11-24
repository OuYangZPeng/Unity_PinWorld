using System;
using UnityEngine;

namespace Gameplay.Objects
{
	[Serializable]
	public class HintCameraPosInfo
	{
		public Vector3 m_cameraPos;

		public Vector3 m_lookPos;

		public ObjectFocusCamera m_focusPoint;

		[HideInInspector]
		public int m_stateSeed;

		public void UpdateSeed(Transform transform)
		{
		}

		public static int CalcSeed(Transform transform, ObjectFocusCamera focusPoint)
		{
			return 0;
		}

		private static int GetHash(Vector3 v)
		{
			return 0;
		}

		public bool CheckSeed(Transform transform)
		{
			return false;
		}

		public void SetFromCurrentView(GameCameraController gameCameraController)
		{
		}
	}
}
