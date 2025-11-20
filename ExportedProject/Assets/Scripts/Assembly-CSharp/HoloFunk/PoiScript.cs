using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Fantasy.API;
using Fantasy.Scripts;
using UnityEngine;

namespace HoloFunk
{
	public class PoiScript : ISongScript
	{
		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass2_0
		{
			public GameObject spectogram;

			internal void _003CExecute_003Eb__0()
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003CExecute_003Ed__2 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			private _003C_003Ec__DisplayClass2_0 _003C_003E8__1;

			private CameraScript _003Ccamera_003E5__2;

			private StrobeLight _003CstrobeLight_003E5__3;

			private GameObject _003Csky_003E5__4;

			private GameObject _003Cwindows_003E5__5;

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
