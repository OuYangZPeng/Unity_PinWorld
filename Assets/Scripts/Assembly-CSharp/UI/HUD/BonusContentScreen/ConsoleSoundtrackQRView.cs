using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

namespace UI.HUD.BonusContentScreen
{
	public class ConsoleSoundtrackQRView : MonoBehaviour
	{
		private enum ViewState
		{
			Downloading = 0,
			QR = 1,
			NoConnection = 2,
			UndefinedError = 3
		}

		private enum RequestErrorType
		{
			None = 0,
			Connection = 1,
			Undefined = 2,
			Canceled = 3
		}

		[Serializable]
		private class DxcdRequest
		{
			public string resource;

			public int max_uses;

			public int ttl_seconds;
		}

		[Serializable]
		private class DxcdResponse
		{
			public bool success;

			public string downloadUrl;

			public string error;
		}

		private struct RequestResult
		{
			public bool m_success;

			public string m_url;

			public RequestErrorType m_errorType;

			public bool m_canRetry;

			public static RequestResult Success(string url)
			{
				return default;
			}

			public static RequestResult Error(RequestErrorType errorType, bool canRetry = true)
			{
				return default;
			}
		}

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CGetRequestResultAsync_003Ed__42 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<RequestResult> _003C_003Et__builder;

			public ConsoleSoundtrackQRView _003C_003E4__this;

			public CancellationToken cancellationToken;

			private Task<RequestResult> _003CrequestTask_003E5__2;

			private bool _003CwasCompleted_003E5__3;

			private TaskAwaiter<RequestResult> _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CProcessLoadingAsync_003Ed__32 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public CancellationToken cancellationToken;

			public ConsoleSoundtrackQRView _003C_003E4__this;

			private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

			private TaskAwaiter<RequestResult> _003C_003Eu__2;

			private TaskAwaiter _003C_003Eu__3;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CRefreshQRCodeWhenExpiredAsync_003Ed__39 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public CancellationToken cancellationToken;

			public ConsoleSoundtrackQRView _003C_003E4__this;

			public int watchVersion;

			public string url;

			private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

			private TaskAwaiter _003C_003Eu__2;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CRequestDownloadUrlAsync_003Ed__47 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<RequestResult> _003C_003Et__builder;

			public ConsoleSoundtrackQRView _003C_003E4__this;

			public CancellationToken cancellationToken;

			private UnityWebRequest _003CactiveRequest_003E5__2;

			private UnityWebRequest _003Crequest_003E5__3;

			private UnityWebRequestAsyncOperation _003Coperation_003E5__4;

			private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CStartRequestAsync_003Ed__43 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<RequestResult> _003C_003Et__builder;

			public ConsoleSoundtrackQRView _003C_003E4__this;

			public CancellationToken cancellationToken;

			private Task<RequestResult> _003CrequestTask_003E5__2;

			private TaskAwaiter<RequestResult> _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CWaitRequestResultAsync_003Ed__44 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<RequestResult> _003C_003Et__builder;

			public CancellationToken cancellationToken;

			public Task<RequestResult> requestTask;

			public ConsoleSoundtrackQRView _003C_003E4__this;

			private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CWaitRetryCooldownAsync_003Ed__46 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public ConsoleSoundtrackQRView _003C_003E4__this;

			public CancellationToken cancellationToken;

			private float _003CfinishTime_003E5__2;

			private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[Header("State Views")]
		[SerializeField]
		private GameObject _downloadingAnim;

		[SerializeField]
		private Image _qrImage;

		[SerializeField]
		private GameObject _noConnection;

		[SerializeField]
		private GameObject _undefinedError;

		[Header("DXCD Configuration")]
		[SerializeField]
		private string _serverUrl;

		[SerializeField]
		private string _appId;

		[SerializeField]
		private string _hmacSecret;

		[SerializeField]
		private string _resourceName;

		[SerializeField]
		private int _maxUses;

		[SerializeField]
		private int _ttlSeconds;

		[SerializeField]
		private float _retryCooldownSeconds;

		[SerializeField]
		private int _qrUrlLifetime;

		[Header("QR Code")]
		[SerializeField]
		private int _qrPixelsPerModule;

		private CancellationTokenSource _enableCancellationTokenSource;

		private CancellationTokenSource _destroyCancellationTokenSource;

		private Task<RequestResult> _requestTask;

		private UnityWebRequest _currentRequest;

		private Texture2D _runtimeQRCodeTexture;

		private UnityEngine.Sprite _runtimeQRCodeSprite;

		private string _runtimeQRCodeURL;

		private int _qrExpirationWatchVersion;

		private bool _hasNonRetryableRequestError;

		private bool _isDestroyed;

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void OnDestroy()
		{
		}

		[AsyncStateMachine(typeof(_003CProcessLoadingAsync_003Ed__32))]
		private Task ProcessLoadingAsync(CancellationToken cancellationToken)
		{
			return null;
		}

		private string GetSavedURL()
		{
			return null;
		}

		private void SaveURL(string url)
		{
		}

		private long GetCurrentTime()
		{
			return 0L;
		}

		private void ApplyURL(string url)
		{
		}

		private void ShowQRCode(string url)
		{
		}

		private void StartQRCodeExpirationWatcher(string url)
		{
		}

		[AsyncStateMachine(typeof(_003CRefreshQRCodeWhenExpiredAsync_003Ed__39))]
		private Task RefreshQRCodeWhenExpiredAsync(string url, int watchVersion, CancellationToken cancellationToken)
		{
			return null;
		}

		private void DestroyRuntimeQRCode()
		{
		}

		private void SetState(ViewState state)
		{
		}

		[AsyncStateMachine(typeof(_003CGetRequestResultAsync_003Ed__42))]
		private Task<RequestResult> GetRequestResultAsync(CancellationToken cancellationToken)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CStartRequestAsync_003Ed__43))]
		private Task<RequestResult> StartRequestAsync(CancellationToken cancellationToken)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CWaitRequestResultAsync_003Ed__44))]
		private Task<RequestResult> WaitRequestResultAsync(Task<RequestResult> requestTask, CancellationToken cancellationToken)
		{
			return null;
		}

		private RequestResult ReadCompletedRequestResult(Task<RequestResult> requestTask)
		{
			return default;
		}

		[AsyncStateMachine(typeof(_003CWaitRetryCooldownAsync_003Ed__46))]
		private Task WaitRetryCooldownAsync(CancellationToken cancellationToken)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CRequestDownloadUrlAsync_003Ed__47))]
		private Task<RequestResult> RequestDownloadUrlAsync(CancellationToken cancellationToken)
		{
			return null;
		}

		private bool IsConnectionError(UnityWebRequest request)
		{
			return false;
		}

		private string ComputeHmacSha256(string data, string secret)
		{
			return null;
		}

		private void ResetEnableCancellationToken()
		{
		}

		private void CancelEnableOperations()
		{
		}

		private void LogExceptionWarning(Exception e)
		{
		}

		private void LogErrorWarning(string msg)
		{
		}
	}
}
