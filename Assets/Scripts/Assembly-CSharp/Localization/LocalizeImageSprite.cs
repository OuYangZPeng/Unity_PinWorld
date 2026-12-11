using UnityEngine;
#if PINWORLD_ENABLE_LOCALIZATION
using UnityEngine.Localization;
#endif
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.UI;

namespace Localization
{
	[RequireComponent(typeof(Image))]
	public class LocalizeImageSprite : MonoBehaviour
	{
#if PINWORLD_ENABLE_LOCALIZATION
		[SerializeField]
		private LocalizedAsset<Sprite> _spriteReference;
#endif

		private Image _image;

		private AsyncOperationHandle<Sprite> _spriteAsyncOperation;

		private void Awake()
		{
		}

		private void OnEnable()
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

		private Sprite GetLocalizedSprite()
		{
			return null;
		}
	}
}
