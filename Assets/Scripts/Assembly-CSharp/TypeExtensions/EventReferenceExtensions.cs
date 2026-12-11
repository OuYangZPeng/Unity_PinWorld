#if PINWORLD_ENABLE_FMOD
using FMOD.Studio;
using FMODUnity;

namespace TypeExtensions
{
	public static class EventReferenceExtensions
	{
		public static bool HasParameterName(this EventReference eventReference, string eventName, bool logError)
		{
			return false;
		}

		public static PARAMETER_ID? GetParameterIdByName(this EventReference eventReference, string eventName, bool logError)
		{
			return null;
		}
	}
}
#endif
