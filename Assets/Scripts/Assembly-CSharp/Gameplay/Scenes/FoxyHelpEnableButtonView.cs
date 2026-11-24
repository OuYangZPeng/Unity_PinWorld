using Gameplay.Tutorial;
using Subtitles;
using UnityEngine;
using UnityEngine.UI;

namespace Gameplay.Scenes
{
	public class FoxyHelpEnableButtonView : MonoBehaviour
	{
		[SerializeField]
		private FoxyHelpController _foxyHelpController;

		[SerializeField]
		private TutorialFoxyHelp _tutorialFoxyHelp;

		[SerializeField]
		private Image _image;

		[SerializeField]
		private Image _offImage;

		[SerializeField]
		private Color _enabledImageColor;

		[SerializeField]
		private Color _disabledImageColor;

		[SerializeField]
		private BaseSoundSFX _enabledSFX;

		[SerializeField]
		private BaseSoundSFX _disabledSFX;

		[SerializeField]
		private bool _autoPlaceOnEnable;

		[SerializeField]
		private RepliqueReference _repliqueForEnable;

		private bool _canActivate;

		private ObjectsPanel _objectsPanel;

		private LevelProgressController _levelProgressController;

		private SubtitlesController _subtitlesController;

		private LevelSwitcher _levelSwitcher;

		private NestingLevelManager _nestingLevelManager;

		private bool _repliqueForEnablePlayed;

		private bool _awakeCalled;

		private bool _anyHelpStarted;

		public bool m_canPlaySFX { get; set; }

		public bool m_canActivate
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnFoxyHelpEnabledChanged(bool value)
		{
		}

		private void UpdateVisible()
		{
		}

		private void UpdateActive()
		{
		}

		public void OnClick()
		{
		}

		private void OnHelpStarted()
		{
		}

		private void OnPlayReplique(Replique replique)
		{
		}

		private void OnCompleteReplique(Replique replique)
		{
		}

		private void EnableHelpController()
		{
		}

		private void OnLevelSwitched(NestingObject nestingObject, NestingLevelManager.NestingInfo nestingInfo)
		{
		}
	}
}
