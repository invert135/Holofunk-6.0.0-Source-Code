using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Fantasy.API;
using Fantasy.Objects;
using UnityEngine;

namespace HoloFunk
{
	public class WeedTime : GameOverEvent
	{
		[CompilerGenerated]
		private sealed class _003CCoroutine_003Ed__7 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public Character[] characters;

			public WeedTime _003C_003E4__this;

			private int _003Ci_003E5__2;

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
			public _003CCoroutine_003Ed__7(int _003C_003E1__state)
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

		[Range(0f, 1f)]
		public float Chance;

		public GameObject ClashRoyaleKing;

		public float BPM;

		public AudioClip Music;

		private bool active;

		public override void OnDeath()
		{
		}

		public override void OnLoadMusic()
		{
		}

		[IteratorStateMachine(typeof(_003CCoroutine_003Ed__7))]
		private IEnumerator Coroutine(Character[] characters)
		{
			return null;
		}
	}
}
