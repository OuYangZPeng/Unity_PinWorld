using Utilities.Patterns;

public class CommandLineData : Singleton<CommandLineData>
{
	public readonly string m_exePath;

	public readonly string m_sceneName;

	public readonly bool? m_noProgress;

	public readonly bool? m_noLocalAchievements;

	public readonly bool? m_noCloudAchievements;

	public readonly bool? m_disableSaving;

	public readonly bool? m_forceEnableCheats;
}
