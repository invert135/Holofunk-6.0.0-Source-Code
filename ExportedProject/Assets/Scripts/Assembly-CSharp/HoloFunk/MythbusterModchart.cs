using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Fantasy.API;
using Fantasy.UI;

namespace HoloFunk
{
	public class MythbusterModchart : ISongScript
	{
		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass2_0
		{
			public int playerIndex;

			internal float _003CExecute_003Eb__0()
			{
				return 0f;
			}

			internal void _003CExecute_003Eb__1(float x)
			{
			}

			internal float _003CExecute_003Eb__2()
			{
				return 0f;
			}

			internal void _003CExecute_003Eb__3(float x)
			{
			}

			internal float _003CExecute_003Eb__4()
			{
				return 0f;
			}

			internal void _003CExecute_003Eb__5(float x)
			{
			}

			internal float _003CExecute_003Eb__6()
			{
				return 0f;
			}

			internal void _003CExecute_003Eb__7(float x)
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003CExecute_003Ed__2 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			private _003C_003Ec__DisplayClass2_0 _003C_003E8__1;

			private Indicator _003CplayerIndicator_003E5__2;

			private int _003CoppIndex_003E5__3;

			private float _003CplayerPos_003E5__4;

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
			public _003CExecute_003Ed__2(int _003C_003E1__state)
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

		public string SongName => null;

		[IteratorStateMachine(typeof(_003CExecute_003Ed__2))]
		public IEnumerator Execute()
		{
			return null;
		}
	}
}
