public static class WindowsFileDialog
{
	public static bool ShowSaveFileDialog(out string path, string title = "Save File", string defaultFileName = "file.json", string defaultExtension = "json", string filter = "JSON files (*.json)|*.json|All files (*.*)|*.*", string initialDirectory = null)
	{
		path = null;
		return false;
	}

	public static bool ShowOpenFileDialog(out string path, string title = "Open File", string defaultExtension = "json", string filter = "JSON files (*.json)|*.json|All files (*.*)|*.*", string initialDirectory = null)
	{
		path = null;
		return false;
	}

	private static bool RunPowerShellDialog(string script, out string path)
	{
		path = null;
		return false;
	}

	private static string BuildSaveFileDialogScript(string title, string defaultFileName, string defaultExtension, string filter, string initialDirectory)
	{
		return null;
	}

	private static string BuildOpenFileDialogScript(string title, string defaultExtension, string filter, string initialDirectory)
	{
		return null;
	}

	private static string BuildInitialDirectoryLine(string initialDirectory)
	{
		return null;
	}

	private static string EscapePowerShellString(string value)
	{
		return null;
	}

	private static string QuoteArgument(string value)
	{
		return null;
	}
}
