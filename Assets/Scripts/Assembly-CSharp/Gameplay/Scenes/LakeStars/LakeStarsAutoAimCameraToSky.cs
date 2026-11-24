using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Gameplay.Objects;
using Gameplay.Scenes.Chest;
using Subtitles;
using UnityEngine;

namespace Gameplay.Scenes.LakeStars
{
	public class LakeStarsAutoAimCameraToSky : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CAimCoroutine_003Ed__12 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public float delay;

			public LakeStarsAutoAimCameraToSky _003C_003E4__this;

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
			public _003CAimCoroutine_003Ed__12(int _003C_003E1__state)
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

		[SerializeField]
		private LakeStarsSceneController _lakeStarsSceneController;

		[SerializeField]
		private RepliqueReference _startAimReplique;

		[SerializeField]
		private HintCameraPosInfo _hintCameraPosInfo;

		[SerializeField]
		private CurveScriptableObject _autorotateTargetCurve;

		[SerializeField]
		private float _delayToAim;

		private GameCameraController _gameCameraController;

		private SubtitlesController _subtitlesController;

		private Transform _cameraTransform;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnBeforeCameraUp()
		{
		}

		private void OnPlayReplique(Replique replique)
		{
		}

		[IteratorStateMachine(typeof(_003CAimCoroutine_003Ed__12))]
		private IEnumerator AimCoroutine(float delay)
		{
			return null;
		}
	}
}
