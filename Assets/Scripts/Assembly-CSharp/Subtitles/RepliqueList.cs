using System;
using System.Collections.Generic;
using Gameplay.Objects;
using Gameplay.Scenes;
using UnityEngine;

namespace Subtitles
{
	[CreateAssetMenu(fileName = "RepliqueList", menuName = "Configs/RepliqueList", order = 0)]
	public class RepliqueList : ScriptableObject, ISerializationCallbackReceiver
	{
		[Serializable]
		public class GroupInfo
		{
			private static readonly HashSet<ObjectPart> _GroupObjects;

			private static readonly List<ObjectPart> _ObjectParts;

			private static readonly HashSet<int> _CollectedGroups;

			public RepliqueObjectsGroupReference m_groupReference;

			public int m_actualGroupCount => 0;

			public CompoundObjectsEventsHandler m_group => null;

			private int GetGroupStoryCount(CompoundObjectsEventsHandler repliqueObjectsGroup)
			{
				return 0;
			}
		}

		public enum Lang
		{
			Ru = 0,
			En = 1,
			Ja = 2,
			Es = 3,
			De = 4,
			Zh = 5,
			ZhHant = 6,
			Fr = 7,
			Ko = 8,
			Th = 9,
			EsMx = 10,
			PtBr = 11,
			It = 12,
			Pl = 13,
			Tr = 14,
			Cs = 15,
			Hu = 16,
			Nl = 17,
			Uk = 18
		}

		public enum VoiceLang
		{
			En = 0,
			Fr = 1,
			De = 2,
			Ru = 3,
			Ko = 4,
			Es = 5,
			Ja = 6,
			Zh = 7
		}

		public LevelInfo m_levelInfo;

		public List<GroupInfo> m_groups;

		public List<Replique> m_repliques;

		[HideInInspector]
		public int m_version;

		[NonSerialized]
		public readonly Dictionary<string, Replique> m_repliquesDict;

		public static Lang m_currentLang;

		public static string m_currentVoiceLangStr;

		public static bool m_showBothLangs;

		private static Lang[] _TextLangs;

		private static string[] _VoiceLangsStr;

		public Replique GetRepliqueByGUID(string guid)
		{
			return null;
		}

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}

		public static string GetLangStrByEnum(Lang lang)
		{
			return null;
		}

		public static string GetVoiceLangStrByEnum(VoiceLang lang)
		{
			return null;
		}

		public static Lang[] GetLanguages()
		{
			return null;
		}

		public static string[] GetVoiceLanguagesStr()
		{
			return null;
		}
	}
}
