using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Fantasy.API;
using Fantasy.Scripts;
using Fantasy.UI;
using UnityEngine;
using UnityEngine.UI;

namespace HoloFunk
{
	public class MercdScript : ISongScript
	{
		[CompilerGenerated]
		private sealed class _003CExecute_003Ed__2 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			private CameraScript _003Ccamera_003E5__2;

			private HUDBounce _003Chud_003E5__3;

			private HealthBar _003ChealthBar_003E5__4;

			private StrobeLight _003CstrobeLight_003E5__5;

			private Image _003Coverlay_003E5__6;

			private GameObject _003Csky_003E5__7;

			private GameObject _003Cwindows_003E5__8;

			private GameObject _003Cspectogram_003E5__9;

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
