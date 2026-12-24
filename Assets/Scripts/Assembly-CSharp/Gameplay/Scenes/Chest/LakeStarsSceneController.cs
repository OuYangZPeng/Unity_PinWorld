using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Audio;
using Configs;
using Gameplay.Objects;
using Subtitles;
using UI;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;

namespace Gameplay.Scenes.Chest
{
	public class LakeStarsSceneController : BaseLevelSceneController
	{
		[Serializable]
		public class MaterialTransitionInfo
		{
			public RepliqueReference m_repliqueReference;

			[Min(0f)]
			public float m_transitionDuration;

			public AnimationCurve m_curve;

			[InspectorName("Background Brightness")]
			public float m_skyBrightness;

			[InspectorName("Star Brightness")]
			public float m_starBrightness;

			[InspectorName("Arc Length")]
			public float m_arcLengthScale;
		}

		[CompilerGenerated]
		private sealed class _003CDelayedEvent_003Ed__64 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public LakeStarsSceneController _003C_003E4__this;

			public UnityEvent onTotalGameplayAndCutscenesCompleted;

			private float _003Ct_003E5__2;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CDelayedEvent_003Ed__64(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003CDelayedMoveCameraToUp_003Ed__62 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public float delay;

			public LakeStarsSceneController _003C_003E4__this;

			public float durationScale;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CDelayedMoveCameraToUp_003Ed__62(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003CShowThanksCoroutine_003Ed__63 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public float delay;

			public LakeStarsSceneController _003C_003E4__this;

			public float showDuration;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CShowThanksCoroutine_003Ed__63(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003CTransitionCoroutine_003Ed__57 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public MaterialTransitionInfo transition;

			public LakeStarsSceneController _003C_003E4__this;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CTransitionCoroutine_003Ed__57(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003CWaitForLastRepliqueCompleted_003Ed__60 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public LakeStarsSceneController _003C_003E4__this;

			public UnityEvent onCompleted;

			private float _003Ct_003E5__2;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CWaitForLastRepliqueCompleted_003Ed__60(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		private static readonly int SKY_BRIGHTNESS = Shader.PropertyToID("_SkyBrightness");

		private static readonly int ARC_LENGTH_SCALE = Shader.PropertyToID("_ArcLengthScale");

		private static readonly int STAR_BRIGHTNESS = Shader.PropertyToID("_StarBrightness");

		[SerializeField]
		private float _musicEndTailDuration;

		[Min(0f)]
		[SerializeField]
		private float _additionalDelayAfterCompleteAndLastReplique;

		[Min(0f)]
		[SerializeField]
		private float _additionalDelayBeforeTotalComplete;

		[Min(0f)]
		[SerializeField]
		private float _delayBeforeStartRepliques;

		[SerializeField]
		private RepliqueList _repliquesList;

#if PINWORLD_ENABLE_FMOD
		[SerializeField]
		private FMODAudioSource _music;
#endif

		[SerializeField]
		private UnityEvent _onGameplayCompleted;

		[SerializeField]
		private UnityEvent _onGameplayAndLastRepliqueCompleted;

		[SerializeField]
		private UnityEvent _onTotalGameplayAndCutscenesCompleted;

		[Header("Material Transition Settings")]
		[SerializeField]
		private Material _skyboxMaterial;

		[SerializeField]
		private MaterialTransitionInfo _initialTransition;

		[SerializeField]
		private bool _usePostTransition;

		[SerializeField]
		private MaterialTransitionInfo _postTransition;

		[SerializeField]
		private MaterialTransitionInfo[] _transitions;

		[Header("Camera Up View")]
		[SerializeField]
		private ObjectFocusCamera _upFocusCamera;

		[SerializeField]
		private AnimationCurve _cameraTransitionCurve;

		[FormerlySerializedAs("_delayBeforeCameraUp")]
		[SerializeField]
		private float _delayBeforeCameraUpMin;

		[SerializeField]
		private float _delayBeforeCameraUpMax;

		[SerializeField]
		private float _camYOffset;

		[SerializeField]
		private float _minCamY;

		[SerializeField]
		private float _camLookOffsetY;

		[SerializeField]
		private float _camLookOffsetXZ;

		[Header("Thanks")]
		[SerializeField]
		private Canvas _thanksCanvas;

		[SerializeField]
		private CanvasGroup _thanksCanvasGroup;

		[FormerlySerializedAs("_delayBeforeShowThanks")]
		[SerializeField]
		private float _delayBeforeShowThanksMin;

		[SerializeField]
		private float _delayBeforeShowThanksMax;

		[SerializeField]
		private float _showThanksDuration;

		[SerializeField]
		private AnimationCurve _showThanksCurve;

		[SerializeField]
		private SimpleFadeImage _endFadeImage;

		[Header("Timings")]
		[SerializeField]
		private float _etalonTimeLeft;

		[SerializeField]
		private float _minDurationsScale;

		[SerializeField]
		private float _maxDurationsScale;

		[Header("Debug")]
		[SerializeField]
		private bool _useDebugSettings;

		[SerializeField]
		private float _debugMusicPosition;

		private LevelProgressController _levelProgressController;

		private HintSystem _hintSystem;

		private ProjectConfig _projectConfig;

		private NestingLevelManager _levelManager;

		private PauseStateController _pauseStateController;

		public readonly Message m_onBeforeCameraUp;

		private bool _onGameplayCompletedCalled;

		private float? _storedSkyBrightness;

		private float? _storedArcLengthScale;

		private float? _storedStarBrightness;

		private Coroutine _transitionCoroutine;

		private bool _lastRepliquePlayed;

		protected override void Awake()
		{
		}

		protected override IEnumerator Start()
		{
			return null;
		}

		internal bool FinaleReady => _repliquesList != null && _repliquesList.m_repliques != null &&
			_repliquesList.m_repliques.Exists(line => line != null && line.m_enabled && !string.IsNullOrWhiteSpace(line.m_textEn)) &&
			_upFocusCamera != null && _thanksCanvas != null && _thanksCanvasGroup != null &&
			_skyboxMaterial != null && _skyboxMaterial.shader.isSupported && _skyboxMaterial.HasProperty("_ArcLengthScale");

		internal string CurrentSubtitle { get; private set; }
		public int PresentedLines { get; private set; }
		public bool CameraRaised { get; private set; }
		public bool ThanksVisible => _thanksCanvas != null && _thanksCanvas.isActiveAndEnabled &&
			_thanksCanvasGroup != null && _thanksCanvasGroup.alpha >= 0.99f;

		private Material runtimeSky;
		private Material previousSky;
		private Coroutine skyTransition;

		internal IEnumerator PlayFinale(Camera camera, Action finished)
		{
			if (!FinaleReady || camera == null || runtimeSky != null) yield break;
			while (PinWorldEntryFlow.IsLoading) yield return null;
			previousSky = RenderSettings.skybox;
			runtimeSky = new Material(_skyboxMaterial);
			RenderSettings.skybox = runtimeSky;
			if (_initialTransition != null) StartSkyTransition(_initialTransition);
			yield return new WaitForSecondsRealtime(_delayBeforeStartRepliques);

			bool chinese = Application.systemLanguage == SystemLanguage.Chinese ||
				Application.systemLanguage == SystemLanguage.ChineseSimplified || Application.systemLanguage == SystemLanguage.ChineseTraditional;
			var lines = _repliquesList.m_repliques.FindAll(line => line != null && line.m_enabled);
			lines.Sort((a, b) => a.m_position.CompareTo(b.m_position));
			foreach (var line in lines)
			{
				CurrentSubtitle = chinese && !string.IsNullOrWhiteSpace(line.m_textZh) ? line.m_textZh : line.m_textEn;
				if (string.IsNullOrWhiteSpace(CurrentSubtitle)) continue;
				PresentedLines++;
				UnityEngine.Debug.Log("[PinWorld Stars] Subtitle " + line.m_id);
				var transition = Array.Find(_transitions ?? Array.Empty<MaterialTransitionInfo>(),
					item => item != null && item.m_repliqueReference.m_guid == line.m_guid);
				if (transition != null) StartSkyTransition(transition);
				// No native voice bank in this migration. Leave enough reading time and let each authored sky cue finish.
				float readingTime = Mathf.Clamp(CurrentSubtitle.Length / (chinese ? 5f : 17f), 4f, 32f);
				float duration = Mathf.Max(readingTime, transition != null ? transition.m_transitionDuration : 0f);
				double start = Time.realtimeSinceStartupAsDouble;
				if (!CameraRaised && transition != null && transition.m_arcLengthScale >= 1f)
				{
					yield return new WaitForSecondsRealtime(Mathf.Max(0f, _delayBeforeCameraUpMin));
					yield return RaiseCamera(camera);
				}
				while (Time.realtimeSinceStartupAsDouble - start < duration) yield return null;
			}
			CurrentSubtitle = null;
			if (!CameraRaised) yield return RaiseCamera(camera);
			if (_usePostTransition && _postTransition != null) StartSkyTransition(_postTransition);
			yield return new WaitForSecondsRealtime(Mathf.Min(_delayBeforeShowThanksMin, _delayBeforeShowThanksMax));
			_thanksCanvasGroup.alpha = 0f;
			_thanksCanvas.gameObject.SetActive(true);
			for (float t = 0f; t < 1f; t += PinWorldFader.Step(_showThanksDuration))
			{
				_thanksCanvasGroup.alpha = Evaluate(_showThanksCurve, t);
				yield return null;
			}
			_thanksCanvasGroup.alpha = 1f;
			if (ThanksVisible) finished?.Invoke();
		}

		private IEnumerator RaiseCamera(Camera camera)
		{
			var from = camera.transform.position;
			var rotation = camera.transform.rotation;
			var to = from;
			to.y = Mathf.Max(_minCamY, from.y + _camYOffset);
			var focus = _upFocusCamera.transform.TransformPoint(_upFocusCamera.m_pointOffset);
			var forward = Vector3.ProjectOnPlane(focus - from, Vector3.up).normalized;
			if (forward.sqrMagnitude < 0.01f) forward = _upFocusCamera.transform.forward;
			var target = Quaternion.LookRotation(forward * _camLookOffsetXZ + Vector3.up * _camLookOffsetY);
			float duration = _cameraTransitionCurve != null && _cameraTransitionCurve.length > 0
				? _cameraTransitionCurve.keys[_cameraTransitionCurve.length - 1].time : 3f;
			for (float t = 0f; t < 1f; t += PinWorldFader.Step(duration))
			{
				float blend = _cameraTransitionCurve != null && _cameraTransitionCurve.length > 0
					? Mathf.Clamp01(_cameraTransitionCurve.Evaluate(t * duration)) : Mathf.SmoothStep(0f, 1f, t);
				camera.transform.SetPositionAndRotation(Vector3.Lerp(from, to, blend), Quaternion.Slerp(rotation, target, blend));
				yield return null;
			}
			camera.transform.SetPositionAndRotation(to, target);
			CameraRaised = true;
			UnityEngine.Debug.Log("[PinWorld Stars] Camera raised");
		}

		private void StartSkyTransition(MaterialTransitionInfo transition)
		{
			if (skyTransition != null) StopCoroutine(skyTransition);
			skyTransition = StartCoroutine(BlendSky(transition));
		}

		private IEnumerator BlendSky(MaterialTransitionInfo transition)
		{
			var from = new Vector3(runtimeSky.GetFloat(SKY_BRIGHTNESS), runtimeSky.GetFloat(STAR_BRIGHTNESS), runtimeSky.GetFloat(ARC_LENGTH_SCALE));
			var to = new Vector3(transition.m_skyBrightness, transition.m_starBrightness, transition.m_arcLengthScale);
			for (float t = 0f; t < 1f; t += PinWorldFader.Step(transition.m_transitionDuration))
			{
				SetSky(Vector3.Lerp(from, to, Evaluate(transition.m_curve, t)));
				yield return null;
			}
			SetSky(to);
		}

		private void SetSky(Vector3 values)
		{
			runtimeSky.SetFloat(SKY_BRIGHTNESS, values.x);
			runtimeSky.SetFloat(STAR_BRIGHTNESS, values.y);
			runtimeSky.SetFloat(ARC_LENGTH_SCALE, values.z);
		}

		private static float Evaluate(AnimationCurve curve, float t) =>
			curve != null && curve.length > 0 ? Mathf.Clamp01(curve.Evaluate(t)) : Mathf.SmoothStep(0f, 1f, t);

		protected override void OnDestroy()
		{
			if (runtimeSky == null) return;
			if (RenderSettings.skybox == runtimeSky) RenderSettings.skybox = previousSky;
			Destroy(runtimeSky);
		}

		private void OnPauseStateChanged(PauseStateController.State prevState, PauseStateController.State newState)
		{
		}

		private void OnPlayReplique(Replique replique)
		{
		}

		private void OnCompleteReplique(Replique replique)
		{
		}

		private void SetCurrentTransition(MaterialTransitionInfo transition)
		{
		}

		[IteratorStateMachine(typeof(_003CTransitionCoroutine_003Ed__57))]
		private IEnumerator TransitionCoroutine(MaterialTransitionInfo transition)
		{
			return null;
		}

		public void OnGameplayComplete()
		{
		}

		public void OnEndTimelineCompleted()
		{
		}

		[IteratorStateMachine(typeof(_003CWaitForLastRepliqueCompleted_003Ed__60))]
		private IEnumerator WaitForLastRepliqueCompleted(UnityEvent onCompleted)
		{
			return null;
		}

		private bool GetMusicTimelinePos(out float timelinePos, out float totalDuration)
		{
			timelinePos = default;
			totalDuration = default;
			return false;
		}

		[IteratorStateMachine(typeof(_003CDelayedMoveCameraToUp_003Ed__62))]
		private IEnumerator DelayedMoveCameraToUp(float delay, float durationScale)
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CShowThanksCoroutine_003Ed__63))]
		private IEnumerator ShowThanksCoroutine(float delay, float showDuration)
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CDelayedEvent_003Ed__64))]
		private IEnumerator DelayedEvent(UnityEvent onTotalGameplayAndCutscenesCompleted)
		{
			return null;
		}

		private void TransitionCameraToUp(float durationScale)
		{
		}
	}
}
