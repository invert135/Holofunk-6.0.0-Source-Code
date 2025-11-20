using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Fantasy.API;
using Fantasy.Game;
using Fantasy.Scripts;
using Fantasy.UI;
using UnityEngine;
using UnityEngine.UI;

namespace HoloFunk
{
	public class RunAndGunScript : ISongScript
	{
		[CompilerGenerated]
		private sealed class _003CExecute_003Ed__2 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public RunAndGunScript _003C_003E4__this;

			private GameMaster _003Cgm_003E5__2;

			private CameraScript _003Ccamera_003E5__3;

			private HUDBounce _003Chud_003E5__4;

			private HealthBar _003ChealthBar_003E5__5;

			private Image _003CwhiteOverlay_003E5__6;

			private float _003Czoom_003E5__7;

			private int _003Ci_003E5__8;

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

		[CompilerGenerated]
		private sealed class _003CElimFlash_003Ed__3 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public float cameraOffset;

			public Color color;

			public int spacing;

			public int amount;

			private CameraScript _003Ccamera_003E5__2;

			private StrobeLight _003CstrobeLight_003E5__3;

			private int _003Ci_003E5__4;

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
			public _003CElimFlash_003Ed__3(int _003C_003E1__state)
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

		[IteratorStateMachine(typeof(_003CElimFlash_003Ed__3))]
		private IEnumerator ElimFlash(Color color, float cameraOffset, int amount, int spacing)
		{
			return null;
		}
	}
}
