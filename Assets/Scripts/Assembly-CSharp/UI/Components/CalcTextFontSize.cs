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

namespace UI.Components
{
	public class CalcTextFontSize : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CCalcCoroutine_003Ed__5 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public CalcTextFontSize _003C_003E4__this;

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
			public _003CCalcCoroutine_003Ed__5(int _003C_003E1__state)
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
		private TextMeshProUGUI _targetText;

		[SerializeField]
		private TextMeshProUGUI _tempText;

#if PINWORLD_ENABLE_LOCALIZATION
		[SerializeField]
		private LocalizedString _customLocalizedString;
#endif

		private readonly Dictionary<char, float> _charSize;

		private void OnEnable()
		{
		}

		[IteratorStateMachine(typeof(_003CCalcCoroutine_003Ed__5))]
		private IEnumerator CalcCoroutine()
		{
			return null;
		}

		private void OnDisable()
		{
		}

#if PINWORLD_ENABLE_LOCALIZATION
		private void OnLocaleChanged(Locale locale)
		{
		}
#endif

		private void Calc()
		{
		}
	}
}
