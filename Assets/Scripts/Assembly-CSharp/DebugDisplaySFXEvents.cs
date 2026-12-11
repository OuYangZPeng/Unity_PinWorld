using System.Collections.Generic;
using Systems;
#if PINWORLD_ENABLE_FMOD
using FMODUnity;
#endif
using UnityEngine;
using Utilities.Patterns;

public class DebugDisplaySFXEvents : AutoCreateMonoSingleton<DebugDisplaySFXEvents>
{
	private class EventDisplayInfo
	{
		public readonly string m_eventName;

		public readonly string m_eventPath;

		public float m_alpha;

		public bool m_isHovered;

		private readonly float _startTime;

		public EventDisplayInfo(string name, string path)
		{
		}

		private bool ShouldStartFading(float duration)
		{
			return false;
		}

		public bool ShouldBeRemoved(float duration, float fadeOutDuration)
		{
			return false;
		}

		public void UpdateAlpha(float duration, float fadeOutDuration)
		{
		}
	}

	private const float DISPLAY_DURATION = 3f;

	private const float FADE_OUT_DURATION = 1f;

	private const int MAX_DISPLAY_EVENTS = 10;

	private const float EVENT_HEIGHT = 25f;

	private const float EVENT_WIDTH = 150f;

	private const float TEXT_WIDTH = 300f;

	private const float MARGIN_RIGHT = 300f;

	private const float MARGIN_TOP = 20f;

	private static readonly Color BACKGROUND_COLOR;

	private static readonly Color TEXT_COLOR;

	private static readonly Color HOVER_COLOR;

	private const int FONT_SIZE = 12;

	private static float _CurrentTime;

	private readonly List<EventDisplayInfo> _displayedEvents;

	private GUIStyle _backgroundStyle;

	private GUIStyle _textStyle;

	private GUIStyle _hoverStyle;

	private bool _stylesInitialized;

	private Cheats _cheats;

	private Camera _camera;

	protected override void Awake()
	{
	}

	private void InitializeStyles()
	{
	}

	private Texture2D CreateColorTexture(Color color)
	{
		return null;
	}

#if PINWORLD_ENABLE_FMOD
	public void OnPlayEvent(EventReference eventReference, Vector3? worldPosition)
	{
	}
#endif

	public void OnPlayEvent(string eventName)
	{
	}

	private void Update()
	{
	}

	private void OnGUI()
	{
	}

	private void CopyToClipboard(string text)
	{
	}

	public void ClearAllEvents()
	{
	}

	public int GetDisplayedEventsCount()
	{
		return 0;
	}

	protected override void OnDestroy()
	{
	}

	private void OnLogSFXEventsChanged(bool logSFXEvents)
	{
	}
}
