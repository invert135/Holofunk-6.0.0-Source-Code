using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Fantasy.Dialogue
{
	[Serializable]
	public class ChangeSpriteEvent : DialogueEvent
	{
		[CompilerGenerated]
		private sealed class _003CExecute_003Ed__8 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public ChangeSpriteEvent _003C_003E4__this;

			public DialogueBox dialogueBox;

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
			public _003CExecute_003Ed__8(int _003C_003E1__state)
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

		public int Portrait;

		public Sprite Sprite;

		public bool Flipped;

		public bool IsOverlay;

		public override bool Advance { get; set; }

		[IteratorStateMachine(typeof(_003CExecute_003Ed__8))]
		public override IEnumerator Execute(DialogueBox dialogueBox)
		{
			return null;
		}
	}
}
