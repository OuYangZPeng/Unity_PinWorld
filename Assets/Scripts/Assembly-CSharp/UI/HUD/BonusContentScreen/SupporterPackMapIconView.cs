using Systems.Platform;
using UnityEngine;
using UnityEngine.UI;

namespace UI.HUD.BonusContentScreen
{
	public class SupporterPackMapIconView : MonoBehaviour
	{
		[SerializeField]
		private GameObject _icon;

		[SerializeField]
		private Image _image;

		[SerializeField]
		private UnityEngine.Sprite _bothSprite;

		[SerializeField]
		private UnityEngine.Sprite _onlySupporterPack;

		[SerializeField]
		private UnityEngine.Sprite _onlySoundtrackPack;

		private BasePlatformApiAccess _platformApiAccess;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnPlatformApiInitialized()
		{
		}

		private void OnDlcInstalled()
		{
		}

		private void UpdateContentUnlocked(bool supporterPackUnlocked, bool soundtrackPackUnlocked)
		{
		}
	}
}
