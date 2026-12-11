using System.Collections.Generic;
using Subtitles;
using TMPro;
using UnityEngine;
#if PINWORLD_ENABLE_LOCALIZATION
using UnityEngine.Localization.Tables;
#endif
using UnityEngine.Serialization;

namespace Localization
{
	[CreateAssetMenu(fileName = "FontBakerConfig", menuName = "Configs/Localization/FontBakerConfig", order = 0)]
	public class FontBakerConfig : ScriptableObject
	{
		[SerializeField]
		private TMP_FontAsset _referencedFontAsset;

		[SerializeField]
		private TMP_FontAsset _referencedDynamicFontAsset;

		[SerializeField]
		private ScriptableObject _thaiFontDoctor;

		[SerializeField]
		private bool _overrideMetrics;

		[Range(0f, 3f)]
		[SerializeField]
		private float _lineHeight;

		[Range(-3f, 3f)]
		[SerializeField]
		private float _baseline;

		[Range(-3f, 3f)]
		[SerializeField]
		private float _ascentLine;

		[Range(-3f, 3f)]
		[SerializeField]
		private float _descentLine;

		[Range(-3f, 3f)]
		[SerializeField]
		private float _asdescentOffset;

		[Range(-3f, 3f)]
		[SerializeField]
		private float _asdescentSpread;

		[Range(-3f, 3f)]
		[SerializeField]
		private float _scale;

		[SerializeField]
		private RepliqueListConfig _sharedRepliqueListConfig;

		[SerializeField]
		private RepliqueList[] _repliqueLists;

		[FormerlySerializedAs("_languages")]
		[SerializeField]
		private RepliqueList.Lang[] _useRepliqueLanguages;

		[TextArea]
		[SerializeField]
		private string _customAdditionalCharacters;

		[SerializeField]
		private TextAsset[] _customAdditionalCharacterFiles;

		[SerializeReference]
		private List<ScriptableObject> _fontCharactersCollections;

#if PINWORLD_ENABLE_LOCALIZATION
		[FormerlySerializedAs("_tables")]
		[SerializeField]
		private StringTable[] _localizationTables;
#endif

		public TMP_FontAsset m_referencedFontAsset => null;

		public TMP_FontAsset m_referencedDynamicFontAsset => null;
	}
}
