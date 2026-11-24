using Configs;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Gameplay.Scenes.Chest
{
	public class RightsLinkHandler : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
	{
		[SerializeField]
		private TextMeshProUGUI _textComponent;

		[SerializeField]
		private string _linkId;

		[SerializeField]
		private string _linkUrl;

		private DemoBuildSettings _demoBuildSettings;

		public void OnPointerClick(PointerEventData eventData)
		{
		}
	}
}
