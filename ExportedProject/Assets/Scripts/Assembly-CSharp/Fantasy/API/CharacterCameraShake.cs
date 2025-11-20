using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Fantasy.Data;
using Fantasy.Game;
using Fantasy.Scripts;
using UnityEngine;

namespace Fantasy.API
{
	public class CharacterCameraShake : CharacterEventHandler
	{
		[CompilerGenerated]
		private sealed class _003CEffectScript_003Ed__10 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public CharacterCameraShake _003C_003E4__this;

			private float _003Cangle_003E5__2;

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
			public _003CEffectScript_003Ed__10(int _003C_003E1__state)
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

		public int Shakes;

		public float ShakeTime;

		public float Distance;

		public float UIDistance;

		private Coroutine coroutine;

		private RectTransform ui;

		private CameraScript camera;

		protected override void Start()
		{
		}

		public override void OnNoteHit(NoteData note, NoteHitType hit)
		{
		}

		public override void OnNoteHold(NoteData note)
		{
		}

		[IteratorStateMachine(typeof(_003CEffectScript_003Ed__10))]
		private IEnumerator EffectScript()
		{
			return null;
		}
	}
}
