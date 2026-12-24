using Gameplay.Scenes;
using UnityEngine;

public sealed class PinWorldMapLayout : MonoBehaviour
{
    public const string ScenePath = "Assets/scenes/Runtime/Map.unity";

    [System.Serializable]
    public sealed class Marker
    {
        public GameLevelInfo level;
        public Vector2 anchor;
        public Sprite back, hover, glow, icon;
    }

    public Sprite map, clouds;
    public Texture2D reveal;
    public Shader revealShader;
    public Marker[] markers;
}
