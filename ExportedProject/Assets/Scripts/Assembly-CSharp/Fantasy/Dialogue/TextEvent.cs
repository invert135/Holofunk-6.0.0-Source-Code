using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Fantasy.Dialogue
{
	[Serializable]
	public class TextEvent : DialogueEvent
	{
		[CompilerGenerated]
		private sealed class _003CExecute_003Ed__13 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public TextEvent _003C_003E4__this;

			public DialogueBox dialogueBox;

			private InputAction _003CskipText_003E5__2;

			private int _003Cc_003E5__3;

			private int _003Ci_003E5__4;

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
			public _003CExecute_003Ed__13(int _003C_003E1__state)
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

		private static char[] SoundIgnoreChars;

		public string Speaker;

		public string Text;

		public AudioClip TextSound;

		public int TextSoundInterval;

		public float TextSpeed;

		public bool SkipInputEvent;

		private bool skip;

		private AudioSource audioSource;

		public override bool Advance { get; set; }

		[IteratorStateMachine(typeof(_003CExecute_003Ed__13))]
		public override IEnumerator Execute(DialogueBox dialogueBox)
		{
			return null;
		}
	}
}
