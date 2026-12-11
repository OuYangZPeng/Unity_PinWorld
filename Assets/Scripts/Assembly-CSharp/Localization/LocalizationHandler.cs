using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
#if PINWORLD_ENABLE_LOCALIZATION
using UnityEngine.Localization;
#endif
#if PINWORLD_ENABLE_LOCALIZATION
using UnityEngine.Localization.Settings;
#endif
using UnityEngine.ResourceManagement.AsyncOperations;
using Utilities.Patterns;

namespace Localization
{
	public class LocalizationHandler : AutoCreateMonoSingleton<LocalizationHandler>
	{
		[CompilerGenerated]
		private sealed class _003CLoadSelectedLocale_003Ed__9 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public LocalizationHandler _003C_003E4__this;

#if PINWORLD_ENABLE_LOCALIZATION
			private AsyncOperationHandle<Locale> _003Casync_003E5__2;
#endif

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
			public _003CLoadSelectedLocale_003Ed__9(int _003C_003E1__state)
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

#if PINWORLD_ENABLE_LOCALIZATION
		private readonly Message<Locale> m_onSelectedLocaleChanged;
#endif

#if PINWORLD_ENABLE_LOCALIZATION
		private Locale _currentLocale;
#endif

#if PINWORLD_ENABLE_LOCALIZATION
		private LocalizationSettings _localizationSettings;
#endif

		private bool _subscribed;

#if PINWORLD_ENABLE_LOCALIZATION
		public Locale m_currentLocale => null;
#endif

		public string m_currentLocaleStr => null;

		private void Init()
		{
		}

		[IteratorStateMachine(typeof(_003CLoadSelectedLocale_003Ed__9))]
		private IEnumerator LoadSelectedLocale()
		{
			return null;
		}

		protected override void OnDestroy()
		{
		}

#if PINWORLD_ENABLE_LOCALIZATION
		private void OnSelectedLocaleChanged(Locale locale)
		{
		}
#endif

#if PINWORLD_ENABLE_LOCALIZATION
		public static void Subscribe(Action<Locale> onLocaleChanged)
		{
		}
#endif

#if PINWORLD_ENABLE_LOCALIZATION
		public static void TryUnscribe(Action<Locale> onLocaleChanged)
		{
		}
#endif
	}
}
