using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using DG.Tweening;
using Fantasy.API;
using Fantasy.Objects;
using Fantasy.Scripts;
using Fantasy.UI;
using UnityEngine;
using UnityEngine.UI;

namespace HoloFunk
{
	public class PettanlovaniaScript : ISongScript
	{
		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass3_0
		{
			public CameraScript camera;

			public Image fadeIn;

			internal float _003CExecute_003Eb__0()
			{
				return 0f;
			}

			internal void _003CExecute_003Eb__1(float x)
			{
			}

			internal void _003CExecute_003Eb__2()
			{
			}

			internal float _003CExecute_003Eb__3()
			{
				return 0f;
			}

			internal void _003CExecute_003Eb__4(float x)
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003CExecute_003Ed__3 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public PettanlovaniaScript _003C_003E4__this;

			private _003C_003Ec__DisplayClass3_0 _003C_003E8__1;

			private Countdown _003Ccountdown_003E5__2;

			private StrobeLight _003CstrobeLight_003E5__3;

			private HealthBar _003ChealthBar_003E5__4;

			private HUDBounce _003ChudBounce_003E5__5;

			private StageController _003Cstage_003E5__6;

			private Image _003Coverlay_003E5__7;

			private Tween _003CcamTween_003E5__8;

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
		private sealed class _003CFloweySirenStrobe_003Ed__4 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public StrobeLight strobeLight;

			public int times;

			private int _003Ci_003E5__2;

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
			public _003CFloweySirenStrobe_003Ed__4(int _003C_003E1__state)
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
		private sealed class _003CHUDShakeEffect_003Ed__5 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public PettanlovaniaScript _003C_003E4__this;

			private RectTransform _003CchartManagers_003E5__2;

			private ChartController _003Cctrl_003E5__3;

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
			public _003CHUDShakeEffect_003Ed__5(int _003C_003E1__state)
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
		private sealed class _003COpponentFadeIn_003Ed__7 : IEnumerator<object>, IEnumerator, IDisposable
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
			public _003COpponentFadeIn_003Ed__7(int _003C_003E1__state)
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

		private bool shakeHud;

		public string SongName => null;

		[IteratorStateMachine(typeof(_003CExecute_003Ed__3))]
		public IEnumerator Execute()
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CFloweySirenStrobe_003Ed__4))]
		private IEnumerator FloweySirenStrobe(StrobeLight strobeLight, int times)
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CHUDShakeEffect_003Ed__5))]
		private IEnumerator HUDShakeEffect()
		{
			return null;
		}

		private void UISetActive(bool active)
		{
		}

		[IteratorStateMachine(typeof(_003COpponentFadeIn_003Ed__7))]
		private IEnumerator OpponentFadeIn()
		{
			return null;
		}
	}
}
