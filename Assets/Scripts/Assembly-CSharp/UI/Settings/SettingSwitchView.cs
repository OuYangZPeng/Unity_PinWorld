using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
#if PINWORLD_ENABLE_LOCALIZATION
using UnityEngine.Localization;
#endif
using UnityEngine.UI;

namespace UI.Settings
{
	public class SettingSwitchView : MonoBehaviour
	{
		public interface IItemData
		{
			string m_name { get; set; }

#if PINWORLD_ENABLE_LOCALIZATION
			LocalizedString m_localizedString { get; set; }
#endif
		}

		public class ItemData<T> : IItemData
		{
			public readonly T m_data;

			public string m_name { get; set; }

#if PINWORLD_ENABLE_LOCALIZATION
			public LocalizedString m_localizedString { get; set; }
#endif

			public ItemData(string name, T data)
			{
			}

#if PINWORLD_ENABLE_LOCALIZATION
			public ItemData(LocalizedString localizedString, T data)
			{
			}
#endif
		}

		[CompilerGenerated]
		private sealed class _003CDelayedUpdateLabel_003Ed__32 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public SettingSwitchView _003C_003E4__this;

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
			public _003CDelayedUpdateLabel_003Ed__32(int _003C_003E1__state)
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
		private Button _prevButton;

		[SerializeField]
		private Button _nextButton;

		[SerializeField]
		private TextMeshProUGUI _label;

		[SerializeField]
		private bool _useLocalizedItems;

		[SerializeField]
		private SettingItemSelectionView _settingItemSelectionView;

		[SerializeField]
		private BaseSoundSFX _gamepadSwitchSound;

#if PINWORLD_ENABLE_LOCALIZATION
		[SerializeField]
		private LocalizedString[] _localizedItems;
#endif

		[SerializeField]
		private string[] _items;

		public readonly Message<int> m_onIndexChanged;

		private int _currentIndex;

		private List<IItemData> _customItems;

		public bool m_useLocalizedItems
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

#if PINWORLD_ENABLE_LOCALIZATION
		public LocalizedString[] m_localizedItems
		{
			get
			{
				return null;
			}
			set
			{
			}
		}
#endif

		public int m_itemCount => 0;

		public int m_currentIndex
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public List<IItemData> m_customItems => null;

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void Start()
		{
		}

		private void OnDisable()
		{
		}

		private void OnDestroy()
		{
		}

#if PINWORLD_ENABLE_LOCALIZATION
		private void OnLocaleChanged(Locale locale)
		{
		}
#endif

		[IteratorStateMachine(typeof(_003CDelayedUpdateLabel_003Ed__32))]
		private IEnumerator DelayedUpdateLabel()
		{
			return null;
		}

		private void OnGamepadLeftPressed()
		{
		}

		private void OnGamepadRightPressed()
		{
		}

		private void OnPrevClick()
		{
		}

		private void OnNextClick()
		{
		}

		private void OnPrevClick(bool byGamepad)
		{
		}

		private void OnNextClick(bool byGamepad)
		{
		}

		public void SetCustomItems(List<IItemData> items)
		{
		}

		public void SetCustomItems(List<IItemData> items, int newCurrentIndex, bool forceUpdateLabel)
		{
		}

		private void SetIndex(int currentIndex, bool playSwitchSound, bool forceUpdateLabel = false)
		{
		}

		public void UpdateLabel()
		{
		}

		private void UpdateButtonsVisible()
		{
		}
	}
}
