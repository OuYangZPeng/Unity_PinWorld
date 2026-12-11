using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Utils;

namespace UI.Settings
{
#if PINWORLD_ENABLE_UTILS_FMOD_DEPENDENT
	public class SetupSelectableNavigation : MonoBehaviour, IPrebakeHandler
#else
	public class SetupSelectableNavigation : MonoBehaviour
#endif
	{
		[Header("Update on Start")]
		[SerializeField]
		private bool _ignoreNonInteractable;

		[Header("Fill")]
		[SerializeField]
		private bool _allowAnySelectable;

		[SerializeField]
		private bool _fillOnPrebake;

		[SerializeField]
		private bool _ignoreNonActive;

		[SerializeField]
		private Selectable[] _selectables;

		private static readonly List<Selectable> _SelectablesTmp;

		private void OnEnable()
		{
		}

		public void UpdateNavigation()
		{
		}

		public void SetSelectables(Selectable[] selectables, bool updateNavigation)
		{
		}

		public void Fill()
		{
		}

		public void OnPrebake()
		{
		}
	}
}
