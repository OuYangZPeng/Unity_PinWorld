using System;
using System.Collections.Generic;
using UI.HUD.SnapMagnetic;
using UnityEngine;
using UnityEngine.Splines;

namespace Gameplay.Scenes
{
	public class TravelLastGroupController : MonoBehaviour
	{
		[Serializable]
		public class TriggerInfo
		{
			public Transform m_sphereTrigger;

			public SplineContainer m_tangentSplineContainer;

			public Transform m_tangent;
		}

		public BaseSnapMagneticSettings m_snapMagneticSettings;

		public SplineContainer m_splinePos;

		public SplineContainer m_splineLook;

		public Transform m_posTransform;

		public Transform m_lookTransform;

		public int m_stepIndex;

		[Min(0.001f)]
		public float m_smoothTime;

		[Min(0.001f)]
		public float m_speed;

		[Min(0.001f)]
		public float m_maxSpeed;

		public int[] m_stepKnotIndexes;

		public AnimationCurve m_startDragCurve;

		[Min(0.01f)]
		public float m_startDragDuration;

		[Min(0.01f)]
		public float m_maxSnapTime;

		public AnimationCurve m_maxSpeedCurve;

		public AnimationCurve m_smoothTimeCurve;

		[Header("Follow")]
		public float m_followSmoothTime;

		public Transform m_lookTangent0;

		public Transform m_tangent0;

		public TriggerInfo[] m_triggerInfos;

		public LevelTravelPanelController _levelTravelPanelController;

		private ObjectsPanel _objectsPanel;

		private ObjectPartPlaceHandler _objectPartPlaceHandler;

		private GameCameraController _gameCameraController;

		private float _currentTime;

		private float _prevPlacedTime;

		private float _targetTime;

		private float _currentSpeed;

		private bool _started;

		private bool? _storedPlaceWhileDrag;

		private readonly List<float> _stepTimes;

		private readonly List<float> _stepTimesLook;

		private Spline _posSpline;

		private Spline _lookSpline;

		private bool _removedPosKnot1;

		private SplineContainer _debugSplineContainer;

		private Vector3 _followPosSpeed;

		private Vector3 _followLookSpeed;

		public float m_currentTime => 0f;

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void OnObjectPlaced(NestingLevelManager.ItemPair arg1, ObjectPart arg2)
		{
		}

		private void OnDestroy()
		{
		}

		private void Update()
		{
		}

		public bool IsReachedIndex(int stepIndex)
		{
			return false;
		}

		public bool IsReachedLastObject()
		{
			return false;
		}

		public void NextStep()
		{
		}

		private void Restart()
		{
		}

		public void StartStep(bool runOnStartLevel, int stepIndex)
		{
		}

		private void InitTangent()
		{
		}

		private void UpdateStepTimes()
		{
		}

		private float GetNormalizedTime(Spline spline, int knotIndex)
		{
			return 0f;
		}

		private float CalcLookTime()
		{
			return 0f;
		}
	}
}
