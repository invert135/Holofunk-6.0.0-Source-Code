using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace Fantasy.Dialogue
{
	public class ChangeDialogueBoxSetEvent : DialogueEvent
	{
		[CompilerGenerated]
		private sealed class _003CExecute_003Ed__5 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public DialogueBox dialogueBox;

			public ChangeDialogueBoxSetEvent _003C_003E4__this;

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

		public int BoxSet;

		public override bool Advance { get; set; }

		[IteratorStateMachine(typeof(_003CExecute_003Ed__5))]
		public override IEnumerator Execute(DialogueBox dialogueBox)
		{
			return null;
		}
	}
}
