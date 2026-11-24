using Rewired.Dev;

namespace RewiredConsts
{
	public static class Action
	{
		[ActionIdFieldInfo(categoryName = "Default", friendlyName = "Back Cancel")]
		public const int Escape = 0;

		[ActionIdFieldInfo(categoryName = "Default", friendlyName = "LeftStickX")]
		public const int LeftStickX = 1;

		[ActionIdFieldInfo(categoryName = "Default", friendlyName = "LeftStickY")]
		public const int LeftStickY = 2;

		[ActionIdFieldInfo(categoryName = "Default", friendlyName = "RightStickX")]
		public const int RightStickX = 3;

		[ActionIdFieldInfo(categoryName = "Default", friendlyName = "RightStickY")]
		public const int RightStickY = 4;

		[ActionIdFieldInfo(categoryName = "Default", friendlyName = "DPadLeft")]
		public const int DPadLeft = 5;

		[ActionIdFieldInfo(categoryName = "Default", friendlyName = "DPadRight")]
		public const int DPadRight = 6;

		[ActionIdFieldInfo(categoryName = "Default", friendlyName = "DPadUp")]
		public const int DPadUp = 7;

		[ActionIdFieldInfo(categoryName = "Default", friendlyName = "DPadDown")]
		public const int DPadDown = 8;

		[ActionIdFieldInfo(categoryName = "Default", friendlyName = "ActionSouth")]
		public const int ActionDown = 9;

		[ActionIdFieldInfo(categoryName = "Default", friendlyName = "ActionNorth")]
		public const int ActionUp = 10;

		[ActionIdFieldInfo(categoryName = "Default", friendlyName = "ActionWest")]
		public const int ActionLeft = 11;

		[ActionIdFieldInfo(categoryName = "Default", friendlyName = "ActionEast")]
		public const int ActionRight = 12;

		[ActionIdFieldInfo(categoryName = "Default", friendlyName = "ZoomIn")]
		public const int ZoomIn = 14;

		[ActionIdFieldInfo(categoryName = "Default", friendlyName = "ZoomOut")]
		public const int ZoomOut = 15;

		[ActionIdFieldInfo(categoryName = "Default", friendlyName = "SelectPanel")]
		public const int SelectPanel = 22;

		[ActionIdFieldInfo(categoryName = "Default", friendlyName = "Pan")]
		public const int Pan = 28;

		[ActionIdFieldInfo(categoryName = "UI", friendlyName = "Back Cancel")]
		public const int UIEscape = 23;

		[ActionIdFieldInfo(categoryName = "UI", friendlyName = "UIHorizontal")]
		public const int UIHorizontal = 19;

		[ActionIdFieldInfo(categoryName = "UI", friendlyName = "UIVertical")]
		public const int UIVertical = 20;

		[ActionIdFieldInfo(categoryName = "UI", friendlyName = "UITabPrev")]
		public const int UITabPrev = 24;

		[ActionIdFieldInfo(categoryName = "UI", friendlyName = "UITabNext")]
		public const int UITabNext = 25;

		[ActionIdFieldInfo(categoryName = "UI", friendlyName = "UIBack")]
		public const int UIBack = 26;

		[ActionIdFieldInfo(categoryName = "UI", friendlyName = "UIAction")]
		public const int UIAction = 27;
	}
}
