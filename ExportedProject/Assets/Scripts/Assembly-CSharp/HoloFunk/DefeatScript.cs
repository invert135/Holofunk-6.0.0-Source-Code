using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using DG.Tweening;
using DG.Tweening.Core;
using Fantasy.API;
using Fantasy.Game;
using Fantasy.Scripts;
using UnityEngine;
using UnityEngine.UI;

namespace HoloFunk
{
	public class DefeatScript : ISongScript
	{
		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass3_0
		{
			public Image sussy;

			public CameraScript camera;

			public Tweener camTween;

			public DOGetter<float> _003C_003E9__6;

			public DOSetter<float> _003C_003E9__7;

			internal void _003CExecute_003Eb__0()
			{
			}

			internal float _003CExecute_003Eb__1()
			{
				return 0f;
			}

			internal void _003CExecute_003Eb__2(float x)
			{
			}

			internal void _003CExecute_003Eb__3()
			{
			}

			internal float _003CExecute_003Eb__6()
			{
				return 0f;
			}

			internal void _003CExecute_003Eb__7(float x)
			{
			}

			internal float _003CExecute_003Eb__4()
			{
				return 0f;
			}

			internal void _003CExecute_003Eb__5(float x)
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003CExecute_003Ed__3 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public DefeatScript _003C_003E4__this;

			private _003C_003Ec__DisplayClass3_0 _003C_003E8__1;

			private GameMaster _003Cgm_003E5__2;

			private Image _003Cwhite_003E5__3;

			private GameObject _003Cskeld_003E5__4;

			private Tweener _003CwhiteTween_003E5__5;

			private AfterImageEffect _003CkoroneAfterImage_003E5__6;

			private AfterImageEffect _003CfubukiAfterImage_003E5__7;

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
		private sealed class _003CAmogusWarning_003Ed__4 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public DefeatScript _003C_003E4__this;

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
			public _003CAmogusWarning_003Ed__4(int _003C_003E1__state)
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

		private Image overlay;

		public string SongName => null;

		[IteratorStateMachine(typeof(_003CExecute_003Ed__3))]
		public IEnumerator Execute()
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CAmogusWarning_003Ed__4))]
		private IEnumerator AmogusWarning()
		{
			return null;
		}
	}
}
