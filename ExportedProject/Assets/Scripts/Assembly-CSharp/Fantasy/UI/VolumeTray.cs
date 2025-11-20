using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Fantasy.Scripts;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Fantasy.UI
{
	public class VolumeTray : InputHandler
	{
		[CompilerGenerated]
		private sealed class _003CFlixelBarTimer_003Ed__20 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public VolumeTray _003C_003E4__this;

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
			public _003CFlixelBarTimer_003Ed__20(int _003C_003E1__state)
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

		[Header("Settings")]
		public float change;

		public float hideDelay;

		[SerializeField]
		[Header("References")]
		private Animator animator;

		[SerializeField]
		private Transform barGroup;

		[SerializeField]
		private AudioClip bleep;

		private InputAction muteBind;

		private InputAction volUpBind;

		private InputAction volDownBind;

		private bool barShown;

		private Coroutine timerCoroutine;

		public string muteKey => null;

		public string volumeUpKey => null;

		public string volumeDownKey => null;

		private void Start()
		{
		}

		public void RebindInputs()
		{
		}

		private void UpdateVolume(float change)
		{
		}

		private void UpdateFlixelBar()
		{
		}

		[IteratorStateMachine(typeof(_003CFlixelBarTimer_003Ed__20))]
		private IEnumerator FlixelBarTimer()
		{
			return null;
		}

		private void Mute()
		{
		}
	}
}
