using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Fantasy.API;
using Fantasy.Scripts;
using UnityEngine;
using UnityEngine.UI;

namespace HoloFunk
{
	public class PaintbucketScript : ISongScript
	{
		[CompilerGenerated]
		private sealed class _003CExecute_003Ed__2 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public PaintbucketScript _003C_003E4__this;

			private Sprite _003Ccountdown3_003E5__2;

			private Sprite _003Ccountdown2_003E5__3;

			private Sprite _003Ccountdown1_003E5__4;

			private Sprite _003CcountdownGo_003E5__5;

			private CameraScript _003Ccamera_003E5__6;

			private Canvas _003CuiOverlays_003E5__7;

			private Image _003CpaintOverlay_003E5__8;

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

		private void CountdownSprite(Transform parent, Sprite sprite)
		{
		}
	}
}
