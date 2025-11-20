using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Fantasy.API;
using Fantasy.Objects;
using Fantasy.Scripts;
using UnityEngine;
using UnityEngine.UI;

namespace HoloFunk
{
	public class RedAndBlackEXScript : ISongScript
	{
		[CompilerGenerated]
		private sealed class _003CExecute_003Ed__2 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public RedAndBlackEXScript _003C_003E4__this;

			private CameraScript _003Ccamera_003E5__2;

			private StageController _003Cstage_003E5__3;

			private AudioClip _003ClightsOff_003E5__4;

			private Image _003CblackOverlay_003E5__5;

			private CameraFocusPoint _003CfocusHaachama_003E5__6;

			private CameraFocusPoint _003CfocusPlayer_003E5__7;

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
		private sealed class _003COpponentFadeOut_003Ed__3 : IEnumerator<object>, IEnumerator, IDisposable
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
			public _003COpponentFadeOut_003Ed__3(int _003C_003E1__state)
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

		[IteratorStateMachine(typeof(_003COpponentFadeOut_003Ed__3))]
		private IEnumerator OpponentFadeOut()
		{
			return null;
		}

		private void UISetActive(bool active)
		{
		}

		private void FireAnimation(StageController stage)
		{
		}
	}
}
