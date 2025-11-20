using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Fantasy.Objects;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Fantasy.Scripts
{
	public class GameOverScript : InputHandler
	{
		[CompilerGenerated]
		private sealed class _003CStartDeath_003Ed__20 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public GameOverScript _003C_003E4__this;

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
			public _003CStartDeath_003Ed__20(int _003C_003E1__state)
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

		public bool AllowDeath;

		public float CameraZ;

		public float BPM;

		public bool HasDied;

		public Character AloeDefault;

		public Character FoobDefault;

		private bool beatBounce;

		private int lastBeat;

		private CameraScript cameraScript;

		public AudioClip GameOverMusic;

		public AudioClip RetrySound;

		public Action GameOverCallback;

		public Character[] Characters;

		public List<InputAction> deathInputs;

		public void UpdateBinds()
		{
		}

		private void Start()
		{
		}

		private void Update()
		{
		}

		private void FuckingDie(InputAction.CallbackContext obj)
		{
		}

		private void ConfirmDeath(InputAction.CallbackContext obj)
		{
		}

		private void GoBack(InputAction.CallbackContext obj)
		{
		}

		[IteratorStateMachine(typeof(_003CStartDeath_003Ed__20))]
		private IEnumerator StartDeath()
		{
			return null;
		}
	}
}
