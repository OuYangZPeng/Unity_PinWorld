using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
#if PINWORLD_ENABLE_LOCALIZATION
using UnityEngine.Localization;
#endif

namespace UI.Settings.SettingItems
{
	public abstract class BaseIntArraySettingItem : BaseSettingItem
	{
		[CompilerGenerated]
		private sealed class _003CDelayedUpdateLabel_003Ed__14 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public BaseIntArraySettingItem _003C_003E4__this;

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
			public _003CDelayedUpdateLabel_003Ed__14(int _003C_003E1__state)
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
		protected SettingSwitchView _view;

		private int _storedIndex;

		private readonly List<SettingSwitchView.IItemData> _items;

		public override bool m_isModified => false;

		protected abstract int m_propertyValue { get; set; }

		protected abstract void FillItems(List<SettingSwitchView.IItemData> items);

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		protected override void OnInit()
		{
		}

#if PINWORLD_ENABLE_LOCALIZATION
		private void OnLocaleChanged(Locale locale)
		{
		}
#endif

		private void UpdateLabel()
		{
		}

		[IteratorStateMachine(typeof(_003CDelayedUpdateLabel_003Ed__14))]
		private IEnumerator DelayedUpdateLabel()
		{
			return null;
		}

		public override void OnLoad()
		{
		}

		public override void Store()
		{
		}

		public override void Apply()
		{
		}

		public override void Revert()
		{
		}

		protected virtual void OnViewIndexChanged(int index)
		{
		}

		public override void OnValueManualUpdated()
		{
		}
	}
}
