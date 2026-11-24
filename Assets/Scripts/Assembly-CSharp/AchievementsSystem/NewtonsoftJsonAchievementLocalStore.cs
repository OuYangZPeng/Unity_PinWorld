using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace AchievementsSystem
{
	public sealed class NewtonsoftJsonAchievementLocalStore : IAchievementLocalStore
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CLoadAsync_003Ed__4 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<LocalAchievementsFile> _003C_003Et__builder;

			public NewtonsoftJsonAchievementLocalStore _003C_003E4__this;

			public int schemaVersion;

			private FileStream _003Cfs_003E5__2;

			private StreamReader _003Csr_003E5__3;

			private TaskAwaiter<string> _003C_003Eu__1;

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
		private struct _003CSaveAsync_003Ed__5 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public NewtonsoftJsonAchievementLocalStore _003C_003E4__this;

			public LocalAchievementsFile file;

			private string _003CelderFilePath_003E5__2;

			private string _003CactualFilePath_003E5__3;

			private string _003CelderFilePathTmp_003E5__4;

			private string _003CactualFilePathTmp_003E5__5;

			private FileStream _003Cfs_003E5__6;

			private StreamWriter _003Csw_003E5__7;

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

		private readonly string _path0;

		private readonly string _path1;

		private readonly JsonSerializerSettings _settings;

		public NewtonsoftJsonAchievementLocalStore(string fileName0, string fileName1)
		{
		}

		[AsyncStateMachine(typeof(_003CLoadAsync_003Ed__4))]
		public Task<LocalAchievementsFile> LoadAsync(int schemaVersion, CancellationToken ct)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CSaveAsync_003Ed__5))]
		public Task SaveAsync(LocalAchievementsFile file, CancellationToken ct)
		{
			return null;
		}
	}
}
