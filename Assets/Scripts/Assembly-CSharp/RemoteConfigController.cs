using RemoteConfigSettings = Configs.RemoteConfigSettings;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Configs;
using Unity.Services.RemoteConfig;
using UnityEngine;

public class RemoteConfigController : MonoBehaviour
{
	[StructLayout((LayoutKind)0, Size = 1)]
	private struct UserAttributes
	{
	}

	[StructLayout((LayoutKind)0, Size = 1)]
	private struct AppAttributes
	{
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CFetch_003Ed__31 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public RemoteConfigController _003C_003E4__this;

		private TaskAwaiter<RuntimeConfig> _003C_003Eu__1;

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
	private struct _003CInitializeRemoteConfigAsync_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		private TaskAwaiter _003C_003Eu__1;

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
	private struct _003CStart_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncVoidMethodBuilder _003C_003Et__builder;

		public RemoteConfigController _003C_003E4__this;

		private TaskAwaiter _003C_003Eu__1;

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

	private static RemoteConfigController _Instance;

	public readonly Message m_onRemoteConfigLoaded;

	private const string REMOTE_SETTINGS_CACHE_KEY = "RemoteSettingsCache";

	private RemoteConfigSettings.Settings _fetchedSettings;

	private RemoteConfigSettings.Settings _fetchedActualSettings;

	private bool _enableFetching;

	private string _fetchedSettingsJson;

	private RemoteConfigService _remoteConfigServiceInstance;

	public static RemoteConfigController m_instance => null;

	public static RemoteConfigSettings.Settings m_settings => null;

	public static RemoteConfigSettings.Settings m_actualSettings => null;

	public bool m_isRemoteConfigLoaded { get; private set; }

	public RemoteConfigSettings.Settings m_fetchedSettings => null;

	public RemoteConfigSettings.Settings m_fetchedActualSettings => null;

	public bool m_enableFetching
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public static void MakeSureInitialized()
	{
	}

	[AsyncStateMachine(typeof(_003CInitializeRemoteConfigAsync_003Ed__28))]
	private Task InitializeRemoteConfigAsync()
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CStart_003Ed__29))]
	private void Start()
	{
	}

	private void OnDestroy()
	{
	}

	[AsyncStateMachine(typeof(_003CFetch_003Ed__31))]
	private Task Fetch()
	{
		return null;
	}

	private void ApplyRemoteConfig(ConfigResponse configResponse)
	{
	}
}
