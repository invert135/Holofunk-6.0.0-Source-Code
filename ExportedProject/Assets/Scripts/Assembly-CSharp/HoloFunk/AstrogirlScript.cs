using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using DG.Tweening;
using Fantasy.API;
using Fantasy.Objects;
using Fantasy.Scripts;
using UnityEngine;

namespace HoloFunk
{
	public class AstrogirlScript : ISongScript
	{
		[CompilerGenerated]
		private sealed class _003CExecute_003Ed__4 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public AstrogirlScript _003C_003E4__this;

			private HUDBounce _003ChudBounce_003E5__2;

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
			public _003CExecute_003Ed__4(int _003C_003E1__state)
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
		private sealed class _003CSineArrowX_003Ed__5 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public AstrogirlScript _003C_003E4__this;

			public NoteLaneController noteCtrl;

			public float endingBeat;

			private float _003CcurSineVal_003E5__2;

			private int _003CindexInArray_003E5__3;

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
			public _003CSineArrowX_003Ed__5(int _003C_003E1__state)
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
		private sealed class _003CSineArrowY_003Ed__6 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public AstrogirlScript _003C_003E4__this;

			public NoteLaneController noteCtrl;

			public float endingBeat;

			private float _003CcurSineVal_003E5__2;

			private int _003CindexInArray_003E5__3;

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
			public _003CSineArrowY_003Ed__6(int _003C_003E1__state)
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
		private sealed class _003C_003Ec__DisplayClass7_0
		{
			public float curSineVal;

			internal float _003CSineArrowShakeY_003Eb__0()
			{
				return 0f;
			}

			internal void _003CSineArrowShakeY_003Eb__1(float x)
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003CSineArrowShakeY_003Ed__7 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public AstrogirlScript _003C_003E4__this;

			public NoteLaneController noteCtrl;

			public float speed;

			public float lastingBeats;

			private _003C_003Ec__DisplayClass7_0 _003C_003E8__1;

			public float intensity;

			private float _003ClastBeat_003E5__2;

			private int _003CindexInArray_003E5__3;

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
			public _003CSineArrowShakeY_003Ed__7(int _003C_003E1__state)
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
		private sealed class _003CStartIntenseBeat_003Ed__8 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public AstrogirlScript _003C_003E4__this;

			public NoteLaneController noteCtrl;

			public float intensity;

			public float endingBeat;

			private int _003Clane_003E5__2;

			private float _003Cmultiplier_003E5__3;

			private int _003ClastGameBeat_003E5__4;

			private int _003ClastBeat_003E5__5;

			private int _003CcurBeat_003E5__6;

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
			public _003CStartIntenseBeat_003Ed__8(int _003C_003E1__state)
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
		private sealed class _003CIntenseBeatReturn_003Ed__9 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public AstrogirlScript _003C_003E4__this;

			public NoteLaneController noteCtrl;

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
			public _003CIntenseBeatReturn_003Ed__9(int _003C_003E1__state)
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
		private sealed class _003CDelayedIntenseBeat_003Ed__10 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public float beatDelay;

			public AstrogirlScript _003C_003E4__this;

			public float intensity;

			public float endingBeat;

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
			public _003CDelayedIntenseBeat_003Ed__10(int _003C_003E1__state)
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
		private sealed class _003C_003Ec__DisplayClass11_0
		{
			public float curSineVal;

			internal float _003CStartVerticalHUDBounce_003Eb__0()
			{
				return 0f;
			}

			internal void _003CStartVerticalHUDBounce_003Eb__1(float x)
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003CStartVerticalHUDBounce_003Ed__11 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public float speed;

			public float endingBeat;

			private _003C_003Ec__DisplayClass11_0 _003C_003E8__1;

			public float intensity;

			private HUDBounce _003ChudBounce_003E5__2;

			private Tween _003ChudTween_003E5__3;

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
			public _003CStartVerticalHUDBounce_003Ed__11(int _003C_003E1__state)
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
		private sealed class _003CStartHUDBounceScale_003Ed__12 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public float intensity;

			public int bounceBeat;

			public float endingBeat;

			private HUDBounce _003Chud_003E5__2;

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
			public _003CStartHUDBounceScale_003Ed__12(int _003C_003E1__state)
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
		private sealed class _003CStartHUDBounceScale_003Ed__13 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public float intensity;

			public float bounceBeat;

			public float endingBeat;

			private HUDBounce _003Chud_003E5__2;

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
			public _003CStartHUDBounceScale_003Ed__13(int _003C_003E1__state)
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
		private sealed class _003CCameraSway_003Ed__16 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public float untilStep;

			private CameraScript _003Ccamera_003E5__2;

			private RectTransform _003Chud_003E5__3;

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
			public _003CCameraSway_003Ed__16(int _003C_003E1__state)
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
		private sealed class _003CSineShakeNotes_003Ed__17 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public bool reverse;

			public AstrogirlScript _003C_003E4__this;

			public float time;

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
			public _003CSineShakeNotes_003Ed__17(int _003C_003E1__state)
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

		private ChartController chartCtrl;

		private Vector3[] OGNotePositions;

		public string SongName => null;

		[IteratorStateMachine(typeof(_003CExecute_003Ed__4))]
		public IEnumerator Execute()
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CSineArrowX_003Ed__5))]
		private IEnumerator SineArrowX(NoteLaneController noteCtrl, float endingBeat)
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CSineArrowY_003Ed__6))]
		private IEnumerator SineArrowY(NoteLaneController noteCtrl, float endingBeat)
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CSineArrowShakeY_003Ed__7))]
		private IEnumerator SineArrowShakeY(NoteLaneController noteCtrl, float speed, float intensity, float lastingBeats)
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CStartIntenseBeat_003Ed__8))]
		private IEnumerator StartIntenseBeat(NoteLaneController noteCtrl, float intensity, float endingBeat)
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CIntenseBeatReturn_003Ed__9))]
		private IEnumerator IntenseBeatReturn(NoteLaneController noteCtrl)
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CDelayedIntenseBeat_003Ed__10))]
		private IEnumerator DelayedIntenseBeat(float beatDelay, float intensity, float endingBeat)
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CStartVerticalHUDBounce_003Ed__11))]
		private IEnumerator StartVerticalHUDBounce(float endingBeat, float intensity, float speed = 1f)
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CStartHUDBounceScale_003Ed__12))]
		public IEnumerator StartHUDBounceScale(int bounceBeat, float intensity, float endingBeat)
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CStartHUDBounceScale_003Ed__13))]
		public IEnumerator StartHUDBounceScale(float bounceBeat, float intensity, float endingBeat)
		{
			return null;
		}

		private void SpinArrow(int lane, float time, bool backwards)
		{
		}

		private void SpinArrows(float time, bool backwards)
		{
		}

		[IteratorStateMachine(typeof(_003CCameraSway_003Ed__16))]
		private IEnumerator CameraSway(float untilStep)
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CSineShakeNotes_003Ed__17))]
		private IEnumerator SineShakeNotes(bool reverse, float time = 1f)
		{
			return null;
		}
	}
}
