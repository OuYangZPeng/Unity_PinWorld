using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Configs;
using UnityEngine;

namespace AchievementsSystem
{
	public static class Achievements
	{
		public class AchievementInfo
		{
			public readonly AchievementDefinition m_definition;

			public readonly int m_currentProgress;

			public readonly int m_maxProgress;

			public AchievementInfo(AchievementDefinition definition, int currentProgress, int maxProgress)
			{
			}
		}

		private class QueueInfo
		{
			public int m_delta;

			public readonly bool m_isProgress;

			public QueueInfo(bool isProgress, int delta = 1)
			{
			}
		}

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CInitialize_003Ed__28 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public AchievementsConfig config;

			public MonoBehaviour behaviour;

			public CancellationToken ct;

			public DemoBuildSettings demoBuildSettings;

			private TaskAwaiter _003C_003Eu__1;

			private TaskAwaiter<LocalAchievementsFile> _003C_003Eu__2;

			private AchievementMerge.MergeResult _003Cmerge_003E5__2;

			private TaskAwaiter<PlatformAchievementSnapshot> _003C_003Eu__3;

			private List<(AchievementDefinition def, bool unlock, int? progressAbs)>.Enumerator _003C_003E7__wrap2;

			private (AchievementDefinition def, bool unlock, int? progressAbs) _003Cop_003E5__4;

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

		[CompilerGenerated]
		private sealed class _003CPlatformWorkerCoroutine_003Ed__31 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			private AchievementDefinition _003Cdef_003E5__2;

			private bool _003CachievementTypeIsProgress_003E5__3;

			private AchievementState _003Cst_003E5__4;

			private Task _003CsaveTask_003E5__5;

			private Task _003Ctask_003E5__6;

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
			public _003CPlatformWorkerCoroutine_003Ed__31(int _003C_003E1__state)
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

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CShutdown_003Ed__29 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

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

		[CompilerGenerated]
		private sealed class _003CWaitForTask_003Ed__32 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public Task task;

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
			public _003CWaitForTask_003Ed__32(int _003C_003E1__state)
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

		public static readonly Message m_OnInitialized;

		public static readonly Message<AchievementInfo> m_OnUnlockAchievement;

		private static AchievementsConfig _Config;

		private static IPlatformAchievements _Platform;

		private static IAchievementLocalStore _Store;

		private static readonly Dictionary<string, AchievementDefinition> _ByInternalId;

		private static readonly Dictionary<string, string> _LegacyToCurrent;

		private static string _ActiveSlotId;

		private static Dictionary<string, AchievementState> _SlotState;

		private static CancellationToken _ct;

		private static bool _InitializeCalled;

		private static bool _Initialized;

		private static bool _ShootingDown;

		private static SemaphoreSlim _Mutex;

		private static readonly Dictionary<string, QueueInfo> _QueueToUnlock;

		private static LocalAchievementsFile _File;

		private static SaveSlotState _Slot;

		private static MonoBehaviour _Behaviour;

		private static float _LastSaveTime;

		public static bool m_IsInitialized => false;

		public static string m_ActiveSlotId => null;

		public static string m_PlatformName => null;

		public static void SetActiveSlot(string slotId)
		{
		}

		[AsyncStateMachine(typeof(_003CInitialize_003Ed__28))]
		public static Task Initialize(MonoBehaviour behaviour, AchievementsConfig config, DemoBuildSettings demoBuildSettings, CancellationToken ct = default(CancellationToken))
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CShutdown_003Ed__29))]
		public static Task Shutdown()
		{
			return null;
		}

		private static void ResetFields()
		{
		}

		[IteratorStateMachine(typeof(_003CPlatformWorkerCoroutine_003Ed__31))]
		private static IEnumerator PlatformWorkerCoroutine()
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CWaitForTask_003Ed__32))]
		private static IEnumerator WaitForTask(Task task)
		{
			return null;
		}

		public static void Unlock(AchievementDefinition achievementDefinition)
		{
		}

		public static void Unlock(string internalId)
		{
		}

		public static void AddProgress(AchievementDefinition definition, int delta)
		{
		}

		public static void AddProgress(string internalId, int delta)
		{
		}

		private static void AddUnlockToQueue(string internalId)
		{
		}

		private static void AddProgressToQueue(string internalId, int delta)
		{
		}

		public static bool IsUnlocked(AchievementDefinition achievementDefinition)
		{
			return false;
		}

		public static bool IsUnlocked(string internalId)
		{
			return false;
		}

		public static int GetProgress(AchievementDefinition achievementDefinition)
		{
			return 0;
		}

		public static int GetProgress(string internalId)
		{
			return 0;
		}

		private static AchievementDefinition GetDef(string internalId)
		{
			return null;
		}

		private static void BuildCatalogMaps(AchievementsConfig config)
		{
		}

		private static string ResolveInternalId(string id)
		{
			return null;
		}

		public static void ResetAllAchievements()
		{
		}

		private static void ResetAllLocalAchievements()
		{
		}

		public static SaveSlotState GetCurrentSlot()
		{
			return null;
		}
	}
}
