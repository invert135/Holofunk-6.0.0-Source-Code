using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Fantasy.API;
using UnityEngine;

namespace HoloFunk
{
	public class UndertaleGameOver : GameOverEvent
	{
		[CompilerGenerated]
		private sealed class _003CDeathScript_003Ed__18 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public UndertaleGameOver _003C_003E4__this;

			private List<GameObject> _003Csouls_003E5__2;

			private List<GameObject> _003CsoulShards_003E5__3;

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
			public _003CDeathScript_003Ed__18(int _003C_003E1__state)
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

		[CompilerGenerated]
		private sealed class _003CContinueScript_003Ed__19 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public UndertaleGameOver _003C_003E4__this;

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
			public _003CContinueScript_003Ed__19(int _003C_003E1__state)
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

		public bool Deltarune;

		public GameObject GameOverText;

		public GameObject SoulPrefab;

		public GameObject ShardPrefab;

		public AudioClip BreakSound;

		public AudioClip ShatterSound;

		public AudioClip ContinueSound;

		public AudioClip Music;

		public string[] Monsters;

		private GameObject menu;

		private bool isMonster;

		private bool canSkip;

		private bool introCompleted;

		private int skipIntroCount;

		private int selection;

		private void Update()
		{
		}

		public override void OnDeath()
		{
		}

		public override void OnLoadMusic()
		{
		}

		[IteratorStateMachine(typeof(_003CDeathScript_003Ed__18))]
		private IEnumerator DeathScript()
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CContinueScript_003Ed__19))]
		private IEnumerator ContinueScript()
		{
			return null;
		}
	}
}
