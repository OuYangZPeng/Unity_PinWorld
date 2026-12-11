#if PINWORLD_ENABLE_LOCALIZATION
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;

public static class RuntimeLocalizationCsvImporter
{
	private sealed class CsvTable
	{
		public readonly string[] m_header;

		public readonly List<Dictionary<string, string>> m_rows;

		private readonly HashSet<string> _columns;

		public int m_count => 0;

		public CsvTable(string[] header, List<Dictionary<string, string>> rows)
		{
		}

		public bool HasColumn(string columnName)
		{
			return false;
		}
	}

	private sealed class RuntimeLocalizationStringTablePatcher : ITablePostprocessor
	{
		private readonly Dictionary<string, CsvTable> _tables;

		private readonly Dictionary<StringTable, int> _appliedVersions;

		private ITablePostprocessor _innerPostprocessor;

		private int _version;

		public void SetInnerPostprocessor(ITablePostprocessor innerPostprocessor)
		{
		}

		public void Register(string tableCollectionName, CsvTable rows)
		{
		}

		public void PostprocessTable(LocalizationTable table)
		{
		}

		public void ApplyToTable(StringTable table)
		{
		}
	}

	private static readonly RuntimeLocalizationStringTablePatcher _Patcher;

	[RuntimeInitializeOnLoadMethod]
	private static void RuntimeInitializeOnLoad()
	{
	}

	public static void ApplyCsvToStringTables(string tableCollectionName, string csvText)
	{
	}

	private static void EnsurePatcherInstalled()
	{
	}

	private static void ApplyRowsToTable(StringTable table, CsvTable rows, string valueColumnName)
	{
	}

	private static CsvTable ReadCsvRows(string csvText)
	{
		return null;
	}
}
#endif
