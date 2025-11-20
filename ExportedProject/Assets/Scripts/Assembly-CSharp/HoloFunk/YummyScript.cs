using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using DG.Tweening;
using DG.Tweening.Core;
using Fantasy.API;
using Fantasy.Scripts;
using Fantasy.UI;
using UnityEngine;
using UnityEngine.UI;

namespace HoloFunk
{
	public class YummyScript : ISongScript
	{
		[CompilerGenerated]
		private sealed class _003CExecute_003Ed__3 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public YummyScript _003C_003E4__this;

			private CameraScript _003Ccamera_003E5__2;

			private HUDBounce _003Chud_003E5__3;

			private GameObject _003Csparkles_003E5__4;

			private GameObject _003Cmogu_003E5__5;

			private Image _003Coverlay_003E5__6;

			private Image _003CflashOverlay_003E5__7;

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
		private sealed class _003C_003Ec__DisplayClass4_0
		{
			public float healthRate;

			public Image maskImage;

			public HealthBar healthBar;

			public DOGetter<float> _003C_003E9__1;

			public DOSetter<float> _003C_003E9__2;

			public TweenCallback _003C_003E9__3;

			internal void _003CPixelOkayu_003Eb__0()
			{
			}

			internal float _003CPixelOkayu_003Eb__1()
			{
				return 0f;
			}

			internal void _003CPixelOkayu_003Eb__2(float x)
			{
			}

			internal void _003CPixelOkayu_003Eb__3()
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003CPixelOkayu_003Ed__4 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			private _003C_003Ec__DisplayClass4_0 _003C_003E8__1;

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
			public _003CPixelOkayu_003Ed__4(int _003C_003E1__state)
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

		private static float OkayuEatenHealth;

		public string SongName => null;

		[IteratorStateMachine(typeof(_003CExecute_003Ed__3))]
		public IEnumerator Execute()
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CPixelOkayu_003Ed__4))]
		private IEnumerator PixelOkayu()
		{
			return null;
		}
	}
}
