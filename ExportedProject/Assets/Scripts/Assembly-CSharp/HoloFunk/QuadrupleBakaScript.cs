using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Fantasy.API;
using UnityEngine;

namespace HoloFunk
{
	public class QuadrupleBakaScript : ISongScript
	{
		[CompilerGenerated]
		private sealed class _003CExecute_003Ed__4 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public QuadrupleBakaScript _003C_003E4__this;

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
			public _003CExecute_003Ed__4(int _003C_003E1__state)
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

		private int bgId;

		private Animator background;

		public string SongName => null;

		[IteratorStateMachine(typeof(_003CExecute_003Ed__4))]
		public IEnumerator Execute()
		{
			return null;
		}

		private void FocusFubuki(bool focus)
		{
		}

		private void NextBackground()
		{
		}

		private void SetBackground(int bg)
		{
		}
	}
}
