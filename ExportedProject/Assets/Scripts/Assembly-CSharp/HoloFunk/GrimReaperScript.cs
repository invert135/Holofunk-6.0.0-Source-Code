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
using UnityEngine.UI;

namespace HoloFunk
{
	public class GrimReaperScript : ISongScript
	{
		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass2_0
		{
			public Countdown countdown;

			public CameraScript camera;

			public StrobeLight strobeLight;

			internal void _003CExecute_003Eb__0(int i, Sprite s, AudioClip a)
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003CExecute_003Ed__2 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public GrimReaperScript _003C_003E4__this;

			private _003C_003Ec__DisplayClass2_0 _003C_003E8__1;

			private HUDBounce _003Chud_003E5__2;

			private HealthBar _003ChealthBar_003E5__3;

			private StageController _003Cstage_003E5__4;

			private Sprite _003CstageBg_003E5__5;

			private Sprite _003CmvBg_003E5__6;

			private Sprite[] _003Cdunno_003E5__7;

			private Sprite[] _003ChaveAGreatNight_003E5__8;

			private Image _003CtextOverlay_003E5__9;

			private SpriteRenderer _003CbgOverlay_003E5__10;

			private int _003CtextIndex_003E5__11;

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
		private sealed class _003COpponentFadeIn_003Ed__3 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			private ChartController _003CoppCtrl_003E5__2;

			private int _003Ci_003E5__3;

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
			public _003COpponentFadeIn_003Ed__3(int _003C_003E1__state)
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

		[IteratorStateMachine(typeof(_003COpponentFadeIn_003Ed__3))]
		private IEnumerator OpponentFadeIn()
		{
			return null;
		}
	}
}
