using System;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class DestroyInBuild : MonoBehaviour
{
    [Flags]
    public enum BuildMask
    {
        Production = 1,
        Switch = 2,
        IOS = 4,
        Android = 8,
        Testing = 16,
        Editor = 32
    }

    public bool m_disableOnly;
    public BuildMask m_activeBuildMask;

    private void Awake()
    {
        if ((m_activeBuildMask & CurrentBuildMask()) != 0) return;
        gameObject.SetActive(false);
        if (!m_disableOnly) Destroy(gameObject);
    }

    private static BuildMask CurrentBuildMask()
    {
        if (Application.isEditor) return BuildMask.Editor;

        var mask = Debug.isDebugBuild ? BuildMask.Testing : BuildMask.Production;
        switch (Application.platform)
        {
            case RuntimePlatform.Switch: return mask | BuildMask.Switch;
            case RuntimePlatform.IPhonePlayer: return mask | BuildMask.IOS;
            case RuntimePlatform.Android: return mask | BuildMask.Android;
            default: return mask;
        }
    }
}
