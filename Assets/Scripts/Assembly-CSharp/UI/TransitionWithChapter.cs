using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Gameplay;
using Gameplay.Scenes;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace UI
{
	public class TransitionWithChapter : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CFadeProcess_003Ed__21 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public TransitionWithChapter _003C_003E4__this;

			private string _003CscenePath_003E5__2;

			private float _003CautoSkipTime_003E5__3;

			private float _003Ct_003E5__4;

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
			public _003CFadeProcess_003Ed__21(int _003C_003E1__state)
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
		private Camera _uiCamera;

		[SerializeField]
		private RawImage _renderedImage;

		[SerializeField]
		private GameObject _titleContainer;

		[SerializeField]
		private TextMeshProUGUI _skipLabel;

		[SerializeField]
		private Image _image;

		[Min(0f)]
		[SerializeField]
		private float _additionalShowTitleDelay;

		[Min(0.0001f)]
		[SerializeField]
		private float _fadeDuration;

		[Min(0f)]
		[SerializeField]
		private float _autoskipDelay;

		[SerializeField]
		private CurveScriptableObject _hideCurve;

		[SerializeField]
		private UnityEvent _onFadeCompletedEvent;

		private SceneLoadSettings _sceneLoadSettings;

		private LevelProgressController _levelProgressController;

		private GameLevelsList _gameLevelsList;

		private bool _skipped;

		private AsyncOperation _loadAsyncOperation;

		private RenderTexture _tempRenderTexture;

		public Color m_imageColor => default;

		private void Awake()
		{
		}

		private void Start()
		{
		}

		private void OnDestroy()
		{
		}

		[IteratorStateMachine(typeof(_003CFadeProcess_003Ed__21))]
		private IEnumerator FadeProcess()
		{
			return null;
		}

		private void LoadScene(string scenePath)
		{
		}

		public void Skip()
		{
		}

		private static float ClampedDT()
		{
			return 0f;
		}
	}
}
