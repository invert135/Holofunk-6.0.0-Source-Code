using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Fantasy.API;
using UnityEngine;

namespace HoloFunk
{
	public class DatingSimGameOver : GameOverEvent
	{
		[CompilerGenerated]
		private sealed class _003CDeathScript_003Ed__9 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public DatingSimGameOver _003C_003E4__this;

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
			public _003CDeathScript_003Ed__9(int _003C_003E1__state)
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

		public GameObject GameOverPrefab;

		public AudioClip DeathSound;

		public AudioClip MoveCursor;

		public AudioClip SelectOption;

		private GameObject menu;

		private bool menuEnabled;

		private int selection;

		private void Update()
		{
		}

		public override void OnDeath()
		{
		}

		[IteratorStateMachine(typeof(_003CDeathScript_003Ed__9))]
		private IEnumerator DeathScript()
		{
			return null;
		}

		public override void OnLoadMusic()
		{
		}
	}
}
