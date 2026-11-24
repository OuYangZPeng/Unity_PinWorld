using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Gameplay.Scenes;
using UnityEngine;

namespace Gameplay.Tutorial
{
	public class TutorialTakeObject : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CShowCoroutine_003Ed__14 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public TutorialTakeObject _003C_003E4__this;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CShowCoroutine_003Ed__14(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		[SerializeField]
		private CanvasGroup _canvasGroup;

		[SerializeField]
		private Transform _targetTutorialPointerPos;

		[SerializeField]
		private RectTransform _pointerImage;

		[SerializeField]
		private CollectableObject _collectableObject;

		[SerializeField]
		private float _delayBeforeShow;

		[SerializeField]
		private float _showDuration;

		[SerializeField]
		private AnimationCurve _showCurve;

		private GameCameraController _gameCameraController;

		private Camera _camera;

		private bool _showed;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnObjectCollect(CollectableObject collectableObject)
		{
		}

		public void ShowTutorial()
		{
		}

		[IteratorStateMachine(typeof(_003CShowCoroutine_003Ed__14))]
		private IEnumerator ShowCoroutine()
		{
			return null;
		}

		private Vector3 GetPosition()
		{
			return default;
		}
	}
}
