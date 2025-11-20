using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Fantasy.API;
using Fantasy.Objects;
using Fantasy.UI;
using UnityEngine;

namespace HoloFunk
{
	public class SonScript : ISongScript
	{
		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass2_0
		{
			public TimerBar timer;

			internal float _003CExecute_003Eb__0()
			{
				return 0f;
			}

			internal void _003CExecute_003Eb__1(float x)
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003CExecute_003Ed__2 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			private _003C_003Ec__DisplayClass2_0 _003C_003E8__1;

			private StageController _003Cstage_003E5__2;

			private GameObject _003Cchoco_003E5__3;

			private GameObject _003Ciofi_003E5__4;

			private GameObject _003Csana_003E5__5;

			private GameObject _003Creine_003E5__6;

			private GameObject _003Cshion_003E5__7;

			private GameObject _003Cazki_003E5__8;

			private GameObject _003Cokayu_003E5__9;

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
