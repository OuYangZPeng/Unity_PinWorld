using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Gameplay;
using Gameplay.Scenes;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace UI
{
	public class TransitionSimple : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CFadeProcess_003Ed__12 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public TransitionSimple _003C_003E4__this;

			private Color _003Ccolor_003E5__2;

			private string _003CscenePath_003E5__3;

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
			public _003CFadeProcess_003Ed__12(int _003C_003E1__state)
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
		private Image _image;

		[Min(0.0001f)]
		[SerializeField]
		private float _fadeDuration;

		[SerializeField]
		private CurveScriptableObject _imageHideCurve;

		[SerializeField]
		private UnityEvent _onFadeCompletedEvent;

		private SceneLoadSettings _sceneLoadSettings;

		private LevelProgressController _levelProgressController;

		private GameLevelsList _gameLevelsList;

		private AsyncOperation _loadAsyncOperation;

		public Color m_imageColor => default;

		private void Awake()
		{
		}

		private void Start()
		{
		}

		[IteratorStateMachine(typeof(_003CFadeProcess_003Ed__12))]
		private IEnumerator FadeProcess()
		{
			return null;
		}

		private void LoadScene(string scenePath)
		{
		}

		private static float ClampedDT()
		{
			return 0f;
		}
	}
}
