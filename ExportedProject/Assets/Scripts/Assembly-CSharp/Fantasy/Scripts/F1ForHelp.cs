using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

namespace Fantasy.Scripts
{
	public class F1ForHelp : InputHandler
	{
		[CompilerGenerated]
		private sealed class _003CScript_003Ed__6 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public F1ForHelp _003C_003E4__this;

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
			public _003CScript_003Ed__6(int _003C_003E1__state)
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

		public TextMeshPro TextPrefab;

		public ParticleSystem ParticlePrefab;

		public AudioClip Sound;

		public bool CanPress;

		private void Awake()
		{
		}

		private void ButtonPressed()
		{
		}

		[IteratorStateMachine(typeof(_003CScript_003Ed__6))]
		private IEnumerator Script()
		{
			return null;
		}
	}
}
