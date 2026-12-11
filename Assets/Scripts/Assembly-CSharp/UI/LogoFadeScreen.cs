using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Video;

namespace UI
{
	public class LogoFadeScreen : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CPlayLogoRoutine_003Ed__6 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public LogoFadeScreen _003C_003E4__this;

			private int _003Ci_003E5__2;

			private BaseLogoView _003Cgroup_003E5__3;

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
			public _003CPlayLogoRoutine_003Ed__6(int _003C_003E1__state)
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
		private VideoPlayer _daedalicLogo;

		[SerializeField]
		private VideoClip _daedalicLogoSteamDeck;

		[SerializeField]
		private BaseLogoView[] _logos;

		[SerializeField]
		private SceneField _scene;

		[SerializeField]
		private bool _disableLoadSceneInEditor;

		private Texture2D startupBackground;

		private void Awake()
		{
			startupBackground = Resources.Load<Texture2D>("icons/iupiup");
			StartCoroutine(PlayLogoRoutine());
		}

		private void OnGUI()
		{
			if (startupBackground == null) return;
			GUI.depth = -1000;
			GUI.color = Color.white;
			GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), startupBackground, ScaleMode.ScaleAndCrop);
		}

		private IEnumerator PlayLogoRoutine()
		{
			yield return new WaitForSecondsRealtime(1.5f);
#if UNITY_EDITOR
			if (_disableLoadSceneInEditor) yield break;
#endif
			PinWorldEntryFlow.Load(_scene);
		}
	}
}
