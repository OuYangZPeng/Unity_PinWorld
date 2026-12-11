using UnityEngine;
using UnityEngine.Rendering;

namespace UnityTemplateProjects
{
#if PINWORLD_ENABLE_URP_RENDERGRAPH
	[RequireComponent(typeof(Volume))]
#endif
	public class AutoFocusDepthOfField : MonoBehaviour
	{
		public class DofSettings
		{
			public readonly Message<float> m_onDOFChanged;

			private float _currentFocusDistance;

			public float m_currentFocusDistance
			{
				get
				{
					return 0f;
				}
				set
				{
				}
			}
		}

		[Range(0f, 59.99f)]
		[SerializeField]
		private float _lerpCoef;

		[Range(1f, 300f)]
		[SerializeField]
		private float _defaultFocalLength;

		[Header("Manual settings")]
		[SerializeField]
		private bool _useManual;

		[Range(1f, 300f)]
		[SerializeField]
		private float _manualFocalLength;

		[Min(0f)]
		[SerializeField]
		private float _manualFocusDistance;

		[Range(1f, 32f)]
		[SerializeField]
		private float _manualAperture;

		[Min(0f)]
		[SerializeField]
		private float _switchToManualDuration;

		[Min(0f)]
		[SerializeField]
		private float _switchFromManualDuration;

		[SerializeField]
		private AnimationCurve _switchCurve;

		private DofSettings _dofSettings;

		private ObjectSelection _objectSelection;

		private NestingLevelManager _levelManager;

		private GameCameraController _cameraController;

		private float _objectToManualCoef;

#if PINWORLD_ENABLE_URP_RENDERGRAPH
		private Volume _volume;
#endif

		private Vector3 _focusPoint;

#if PINWORLD_ENABLE_URP_RENDERGRAPH
		private CustomDepthOfField _dof;
#endif

		private ObjectFocusCamera _currentFocusCamera;

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDestroy()
		{
		}

		public void SetUseManual(bool useManual)
		{
		}

		private void OnCurrentObjectChanged(ObjectFocusCamera focusCamera)
		{
		}

		private void Update()
		{
		}
	}
}
