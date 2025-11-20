using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Fantasy.API;
using Fantasy.Objects;
using Fantasy.Scripts;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace HoloFunk
{
	public class EndOfALifeScript : ISongScript
	{
		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass5_0
		{
			public RenderHandler renderHandler;

			public Shader oShader;

			public CameraScript camera;

			internal void _003CExecute_003Eb__0()
			{
			}

			internal void _003CExecute_003Eb__1()
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003CExecute_003Ed__5 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public EndOfALifeScript _003C_003E4__this;

			private _003C_003Ec__DisplayClass5_0 _003C_003E8__1;

			private Character _003CsittingCalli_003E5__2;

			private Character _003CstandingCalli_003E5__3;

			private Character _003CoppCalli_003E5__4;

			private GameObject _003CregularStage_003E5__5;

			private Image _003CwhiteOverlay_003E5__6;

			private SpriteRenderer _003CbgOverlay_003E5__7;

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
			public _003CExecute_003Ed__5(int _003C_003E1__state)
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
		private sealed class _003CLyrics_003Ed__8 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public EndOfALifeScript _003C_003E4__this;

			private List<float>.Enumerator _003C_003E7__wrap1;

			private float _003Cstep_003E5__3;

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
			public _003CLyrics_003Ed__8(int _003C_003E1__state)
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

			private void _003C_003Em__Finally1()
			{
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		private TextMeshProUGUI topLyrics;

		private TextMeshProUGUI midLyrics;

		private TextMeshProUGUI botLyrics;

		private Dictionary<float, string> lyrics;

		private Dictionary<float, Action<TextMeshProUGUI, TextMeshProUGUI, TextMeshProUGUI>> specialEvents;

		public string SongName => null;

		[IteratorStateMachine(typeof(_003CExecute_003Ed__5))]
		public IEnumerator Execute()
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CLyrics_003Ed__8))]
		public IEnumerator Lyrics()
		{
			return null;
		}
	}
}
