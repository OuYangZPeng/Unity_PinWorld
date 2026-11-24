using System.Net.Http;
using System.Text.RegularExpressions;

public static class GoogleSheetCsvSyncLoader
{
	private static readonly Regex SHEET_ID_REGEX;

	private static readonly Regex GID_REGEX;

	private static readonly HttpClient HTTP_CLIENT;

	public static string LoadCsvFromGoogleSheet(string googleSheetUrlWithSheet)
	{
		return null;
	}

	public static string ConvertGoogleSheetUrlToCsvExportUrl(string googleSheetUrlWithSheet)
	{
		return null;
	}

	private static bool ValidateDownloadedContent(string text, string url)
	{
		return false;
	}
}
