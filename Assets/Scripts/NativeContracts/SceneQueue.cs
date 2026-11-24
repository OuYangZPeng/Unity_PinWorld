using Object = UnityEngine.Object;
using Component = UnityEngine.Component;
using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using GD.MinMaxSlider;
using Sirenix.OdinInspector;
using UnityCommon;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;
using UnityEngine.UI;
using Utilities.Math;
using Utilities.Patterns;
public class SceneQueue
{
	private interface IQueueAction
	{
		void Execute(SceneQueue queue);

		void Cancel(SceneQueue queue);

		bool NeedsShowingLoadingScreen();

		void ApplyToSceneLoadCount(string path, ref int count);

		bool IsLoading(string path);
	}

	private class LoadAction : IQueueAction
	{
		private readonly string _sceneName;

		private readonly LoadSceneMode _mode;

		private readonly bool _isAsync;

		private readonly Action<Scene> _onLoaded;

		private readonly Action _onCanceled;

		private readonly Action<object> _extraBindings;

		private readonly bool _needShowLoadingScreen;

		private SceneQueue _queue;

		private bool _isLoading;

		public LoadSceneMode m_mode => (LoadSceneMode)0;

		public LoadAction(string sceneName, LoadSceneMode mode, bool isAsync, Action<Scene> onLoaded, Action onCanceled, Action<object> extraBindings, bool needShowLoadingScreen)
		{
		}

		public void Execute(SceneQueue queue)
		{
		}

		public void Cancel(SceneQueue queue)
		{
		}

		public bool NeedsShowingLoadingScreen()
		{
			return false;
		}

		public void ApplyToSceneLoadCount(string path, ref int count)
		{
		}

		public bool IsLoading(string path)
		{
			return false;
		}

		private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
		{
		}

		public override string ToString()
		{
			return null;
		}
	}

	private class UnloadAction : IQueueAction
	{
		private readonly string _sceneName;

		private readonly Scene _scene;

		private readonly Action<Scene> _onUnloaded;

		private readonly Action _onCanceled;

		private readonly bool _needShowLoadingScreen;

		private SceneQueue _queue;

		private bool _isUnloading;

		public UnloadAction(string sceneName, Action<Scene> onUnloaded, Action onCanceled, bool needShowLoadingScreen)
		{
		}

		public UnloadAction(Scene scene, Action<Scene> onUnloaded, Action onCanceled, bool needShowLoadingScreen)
		{
		}

		public void Execute(SceneQueue queue)
		{
		}

		public void Cancel(SceneQueue queue)
		{
		}

		private void OnSceneUnloaded(Scene scene)
		{
		}

		public bool NeedsShowingLoadingScreen()
		{
			return false;
		}

		public void ApplyToSceneLoadCount(string path, ref int count)
		{
		}

		public bool IsLoading(string path)
		{
			return false;
		}

		public override string ToString()
		{
			return null;
		}
	}

	public bool m_manualHideLoadingScreen;

	public bool m_disableLoadUnloadOnce;

	public readonly Message m_onBeforeExecute;

	public readonly Message m_onClear;

	private readonly Queue<IQueueAction> _loadQueue;

	private IQueueAction _current;

	private LoadingScreenBase _loadingScreen;

	private bool _clearing;

	private bool _animationsDisabled;

	private static Scene? _DontDestoryOnLoadScene;

	public bool m_queueIsEmpty => false;

	public bool m_isLoadingScreenActive => false;

	private void InitLoadingScreen()
	{
	}

	public void LoadScene(string sceneName, LoadSceneMode mode, Action<Scene> onLoaded = null, Action onCanceled = null, Action<object> extraBindings = null, bool needShowLoadingScreen = true)
	{
	}

	public void LoadMultipleScenes(string[] sceneNames, LoadSceneMode mode, Action<Scene[]> onLoaded = null, Action onCanceled = null, Action<object> extraBindings = null, bool needShowLoadingScreen = true)
	{
	}

	public void LoadSceneAsync(string sceneName, LoadSceneMode mode, Action<Scene> onLoaded = null, Action onCanceled = null, Action<object> extraBindings = null, bool needShowLoadingScreen = true)
	{
	}

	public void LoadMultipleScenesAsync(string[] sceneNames, LoadSceneMode mode, Action<Scene[]> onLoaded = null, Action<object> extraBindings = null, bool needShowLoadingScreen = true, Action onCanceled = null)
	{
	}

	public void UnloadSceneAsync(string scenePath, Action<Scene> onUnloaded = null, bool needShowLoadingScreen = false, Action onCanceled = null)
	{
	}

	public void UnloadSceneAsync(Scene scene, Action<Scene> onUnloaded = null, Action onCanceled = null, bool needShowLoadingScreen = false)
	{
	}

	private void CheckNext()
	{
	}

	public void ManualHideLoadingScreen()
	{
	}

	private void OnLoadingScreenShowed()
	{
	}

	public bool IsDisabledLoadOrUnload()
	{
		return false;
	}

	public bool IsUnloadable(string scenePath)
	{
		return false;
	}

	public bool IsSceneLoadedOrLoading(string scenePath)
	{
		return false;
	}

	public bool IsLoadingSingleMode()
	{
		return false;
	}

	public void ClearQueue()
	{
	}

	private static bool IsValidScenePath(string scenePath)
	{
		return false;
	}

	public void DisableLoadAnimations()
	{
	}

	public static Scene GetDontDestoyOnLoadScene()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	public void LogScenesInQueue()
	{
	}
}
