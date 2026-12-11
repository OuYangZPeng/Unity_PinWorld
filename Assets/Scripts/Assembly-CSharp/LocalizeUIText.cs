using UnityEngine;
#if PINWORLD_ENABLE_LOCALIZATION
using UnityEngine.Localization;
#endif
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.UI;

[RequireComponent(typeof(Text))]
public class LocalizeUIText : MonoBehaviour
{
#if PINWORLD_ENABLE_LOCALIZATION
	[SerializeField]
	private LocalizedString _stringReference;
#endif

	private Text _text;

	private AsyncOperationHandle<string> _stringAsyncOperation;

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

	private string GetLocalizedString()
	{
		return null;
	}
}
