using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Fantasy.API;
using Fantasy.Objects;
using Fantasy.Scripts;
using Fantasy.UI;
using UnityEngine;

namespace HoloFunk
{
	public class DoogScript : ISongScript
	{
		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass3_0
		{
			public HealthBar healthBar;

			internal void _003CExecute_003Eb__1()
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003CExecute_003Ed__3 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public DoogScript _003C_003E4__this;

			private _003C_003Ec__DisplayClass3_0 _003C_003E8__1;

			private StageController _003Cstage_003E5__2;

			private Character _003Ckone_003E5__3;

			private AfterImageEffect _003CkoroneAfterImage_003E5__4;

			private Animator _003Cchainsaw_003E5__5;

			private Character _003Cplayer_003E5__6;

			private CameraScript _003Ccamera_003E5__7;

			private HUDBounce _003Chud_003E5__8;

			private Character _003Caloe_003E5__9;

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
			public _003CExecute_003Ed__3(int _003C_003E1__state)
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
		private sealed class _003CDebugScript_003Ed__4 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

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
			public _003CDebugScript_003Ed__4(int _003C_003E1__state)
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

		private bool guitarHero;

		public string SongName => null;

		[IteratorStateMachine(typeof(_003CExecute_003Ed__3))]
		public IEnumerator Execute()
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CDebugScript_003Ed__4))]
		private IEnumerator DebugScript()
		{
			return null;
		}

		private void Toggle5Key(float time)
		{
		}
	}
}
