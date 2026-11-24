using System.Collections.Generic;
using UI.Settings.SettingItems;
using UnityEngine;

namespace UI.Settings
{
	public class SettingItemDescriptionView : MonoBehaviour
	{
		[SerializeField]
		private LocalizeTextMeshPro _descriptionLabel;

		[SerializeField]
		private Transform _itemSelectionViewsContainer;

		private readonly List<SettingItemSelectionView> _itemSelectionViews;

		private SettingItemSelectionView _currentSelectionView;

		private BaseSettingItem _currentSettingItem;

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void OnHoveredChanged(SettingItemSelectionView itemView, bool hovered)
		{
		}

		private void UpdateDescriptionLabel()
		{
		}
	}
}
