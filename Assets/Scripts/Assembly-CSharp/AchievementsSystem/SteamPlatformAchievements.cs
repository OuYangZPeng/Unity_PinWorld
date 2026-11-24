using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

namespace AchievementsSystem
{
	public sealed class SteamPlatformAchievements : IPlatformAchievements
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CInitializeAsync_003Ed__10 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public SteamPlatformAchievements _003C_003E4__this;

			public AchievementsConfig config;

			public CancellationToken ct;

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
		private struct _003CWaitUntilReadyAsync_003Ed__11 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public SteamPlatformAchievements _003C_003E4__this;

			public CancellationToken ct;

			private CancellationTokenRegistration _003C_003E7__wrap1;

			private TaskAwaiter<bool> _003C_003Eu__1;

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

		private TaskCompletionSource<bool> _readyTcs;

		private AchievementsConfig _config;

		public string PlatformName => null;

		public bool IsAvailable { get; private set; }

		public bool SupportsProgress => false;

		[AsyncStateMachine(typeof(_003CInitializeAsync_003Ed__10))]
		public Task InitializeAsync(AchievementsConfig config, CancellationToken ct)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CWaitUntilReadyAsync_003Ed__11))]
		public Task WaitUntilReadyAsync(CancellationToken ct)
		{
			return null;
		}

		private void OnInitialized(bool isOk)
		{
		}

		public Task<PlatformAchievementSnapshot> FetchSnapshotAsync(AchievementsConfig config, CancellationToken ct)
		{
			return null;
		}

		public Task UnlockAsync(AchievementDefinition def, CancellationToken ct)
		{
			return null;
		}

		public Task ReportProgressAsync(AchievementDefinition def, int absoluteProgress, CancellationToken ct)
		{
			return null;
		}

		public Task FlushAsync(CancellationToken ct)
		{
			return null;
		}

		public Task ResetAllAchievementsUnsafeAsync(CancellationToken ct)
		{
			return null;
		}
	}
}
