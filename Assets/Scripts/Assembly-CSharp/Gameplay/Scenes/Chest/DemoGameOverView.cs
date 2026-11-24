using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Systems.Feedback;
using Configs;
using GameInput;
using TMPro;
using UI;
using UI.HUD;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace Gameplay.Scenes.Chest
{
	[RequireComponent(typeof(Canvas))]
	public class DemoGameOverView : BaseScreenView
	{
		[CompilerGenerated]
		private sealed class _003CMailCopiedAnim_003Ed__53 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public DemoGameOverView _003C_003E4__this;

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
			public _003CMailCopiedAnim_003Ed__53(int _003C_003E1__state)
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
		private sealed class _003CShowAnim_003Ed__35 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public DemoGameOverView _003C_003E4__this;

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
			public _003CShowAnim_003Ed__35(int _003C_003E1__state)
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
		private bool _showOnAwake;

		[SerializeField]
		protected GameObject _containerOnline;

		[SerializeField]
		protected GameObject _containerOffline;

		[SerializeField]
		protected Selectable _gamepadFirstSelectedItemOnline;

		[SerializeField]
		protected Selectable _gamepadFirstSelectedItemOffline;

		[SerializeField]
		private string _joinUsUrl;

		[SerializeField]
		private string _spotifyUrl;

		[SerializeField]
		private TextMeshProUGUI _websiteLabel;

		[SerializeField]
		private TextMeshProUGUI _mailLabel;

		[SerializeField]
		private TextMeshProUGUI _twitterLabel;

		[SerializeField]
		private TextMeshProUGUI _instagramLabel;

		[SerializeField]
		private SceneField _mainMenuScene;

		[SerializeField]
		private CanvasGroup _canvasGroup;

		[SerializeField]
		private CanvasGroup _hideGroup;

		[SerializeField]
		private AnimationCurve _showCurve;

		[Min(0f)]
		[SerializeField]
		private float _showDuration;

		[RequiredField]
		[SerializeField]
		private SimpleFadeImage _fadeImage;

		[Header("Mail Copied Text")]
		[SerializeField]
		private CanvasGroup _mailCopyedTextGroup;

		[FormerlySerializedAs("_mailCopyedTextDuration")]
		[SerializeField]
		private float _mailCopiedTextDuration;

		[FormerlySerializedAs("_mailCopyedTextCurve")]
		[SerializeField]
		private AnimationCurve _mailCopiedTextCurve;

		private ProjectConfig _projectConfig;

		private ProgressManager _progressManager;

		private FeedbackController _feedbackController;

		private DemoBuildSettings _demoBuildSettings;

		private PauseButtonView _pauseButtonView;

		private Coroutine _mailCopiedAnimCoroutine;

		protected override bool m_autoActivateMenuInput => false;

		public override bool m_autoDisableCamera => false;

		public override Selectable m_gamepadFirstSelectedItem => null;

		protected override void Awake()
		{
		}

		protected override void OnDestroy()
		{
		}

		public override void Show()
		{
		}

		[IteratorStateMachine(typeof(_003CShowAnim_003Ed__35))]
		private IEnumerator ShowAnim()
		{
			return null;
		}

		public void OnWebsiteClick()
		{
		}

		public void OoTwitterClick()
		{
		}

		public void OnMailClick()
		{
		}

		public void OnInstagramClick()
		{
		}

		public void OnMainMenuClick()
		{
		}

		public void OnSpotifyClick()
		{
		}

		public void OnResetGameClick()
		{
		}

		public void OnWishlistClick()
		{
		}

		public void OnBuyClick()
		{
		}

		public void OnSendFeedbackClick()
		{
		}

		public void OnJoinUsClick()
		{
		}

		private void OnFadeCompleted()
		{
		}

		private void OnResetGameFadeCompleted()
		{
		}

		private float GetRestartAfterSeconds()
		{
			return 0f;
		}

		private bool RestartApp()
		{
			return false;
		}

		private uint RunProcess(string path, string runDirectory)
		{
			return 0u;
		}

		private string GetExePath()
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CMailCopiedAnim_003Ed__53))]
		private IEnumerator MailCopiedAnim()
		{
			return null;
		}

		public override void UpdateBackPressed(InputController inputController)
		{
		}

		public override bool CanTogglePause()
		{
			return false;
		}
	}
}
