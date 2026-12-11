namespace PinWorld
{
	public sealed class Layer
	{
		public sealed class Mask
		{
			public const int Default = 1;

			public const int TransparentFX = 2;

			public const int IgnoreRaycast = 4;

			public const int Water = 16;

			public const int UI = 32;

			public const int PanelObject = 64;

			public const int LevelObject = 128;

			public const int DragObject = 256;

			public const int Fader = 512;

			public const int Walls = 1024;

			public const int ColliderForPanelObject = 2048;

			public const int UnlitOpaque = 4096;

			public const int MapShadows = 8192;

			public const int DynamicLevelObject = 16384;

			public const int DepthOnly = 32768;

			public const int MapCanvas3d = 65536;

			public const int ObjectOverMapCanvas3d = 131072;

			public const int CanvasOver3d = 262144;

			public const int NestingObject = 524288;

			public const int NestingObjectOutline = 1048576;

			public const int GravityGroundRaycast = 2097152;

			public const int IgnoreByReflection = 4194304;

			public const int ColliderForGravityAndRaycast = 8388608;

			public const int ObjectsPanel = 16777216;
		}

		public const int Default = 0;

		public const int TransparentFX = 1;

		public const int IgnoreRaycast = 2;

		public const int Water = 4;

		public const int UI = 5;

		public const int PanelObject = 6;

		public const int LevelObject = 7;

		public const int DragObject = 8;

		public const int Fader = 9;

		public const int Walls = 10;

		public const int ColliderForPanelObject = 11;

		public const int UnlitOpaque = 12;

		public const int MapShadows = 13;

		public const int DynamicLevelObject = 14;

		public const int DepthOnly = 15;

		public const int MapCanvas3d = 16;

		public const int ObjectOverMapCanvas3d = 17;

		public const int CanvasOver3d = 18;

		public const int NestingObject = 19;

		public const int NestingObjectOutline = 20;

		public const int GravityGroundRaycast = 21;

		public const int IgnoreByReflection = 22;

		public const int ColliderForGravityAndRaycast = 23;

		public const int ObjectsPanel = 24;
	}
}
