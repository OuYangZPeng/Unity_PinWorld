using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using LeTai.TrueShadow;
using Subtitles;
using TMPro;
using UnityEngine;

namespace Gameplay.Scenes.LastScene
{
	public class LastSceneBenSubtitlesHandler : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass26_0
		{
			public LastSceneBenSubtitlesHandler _003C_003E4__this;

			public int charIndex;

			internal void _003CShowCharacter_003Eb__0(float progress)
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003CShowCharacter_003Ed__26 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public LastSceneBenSubtitlesHandler _003C_003E4__this;

			public int charIndex;

			private _003C_003Ec__DisplayClass26_0 _003C_003E8__1;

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
			public _003CShowCharacter_003Ed__26(int _003C_003E1__state)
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
		private SubtitlesController _subtitlesController;

		[SerializeField]
		private TextMeshProUGUI m_repliqueText;

		[SerializeField]
		private TrueShadow _textGlow;

		[SerializeField]
		private float _repliqueTimeOffset;

		[SerializeField]
		private float _showCharacterDuration;

		[SerializeField]
		private Gradient _colorGradient;

		private readonly List<int> _wordInfos;

		private int _currentRecordingWord;

		private bool _onProcessStarted;

		private int _prevProcessedCharIndex;

		private float _initialTextAlpha;

		private Color[] _characterColors;

		private bool[] _characterShowed;

		private int _lastShowedIndex;

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void OnPreRenderText(TMP_TextInfo textInfo)
		{
		}

		private void OnPageSwitched(int pageIndex)
		{
		}

		private void OnStartPages()
		{
		}

		private void UpdateTextInfo()
		{
		}

		private void Update()
		{
		}

		private void LateUpdate()
		{
		}

		private void DoTimingsReplay(SubtitleTimings subtitleTimings)
		{
		}

		private void HidePageCharacters()
		{
		}

		private void ApplyCharacterAlphas(TMP_TextInfo textInfo)
		{
		}

		[IteratorStateMachine(typeof(_003CShowCharacter_003Ed__26))]
		private IEnumerator ShowCharacter(int charIndex)
		{
			return null;
		}

		private Color GetCharacterColor(int charIndex)
		{
			return default;
		}

		private void SetCharacterColor(int charIndex, Color color)
		{
		}

		private bool GetCharacterShowed(int charIndex)
		{
			return false;
		}

		private void SetCharacterShowed(int charIndex)
		{
		}
	}
}
