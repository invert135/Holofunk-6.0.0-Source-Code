using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace Fantasy.Dialogue
{
	public class TweenSpriteAlphaEvent : DialogueEvent
	{
		[CompilerGenerated]
		private sealed class _003CExecute_003Ed__11 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public TweenSpriteAlphaEvent _003C_003E4__this;

			public DialogueBox dialogueBox;

			private TweenerCore<Color, Color, ColorOptions> _003Ctween_003E5__2;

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
			public _003CExecute_003Ed__11(int _003C_003E1__state)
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

		public int SpriteID;

		public float Alpha;

		public float Delay;

		public float Time;

		public Ease Ease;

		public bool WaitForCompletion;

		public bool IsOverlay;

		public override bool Advance { get; set; }

		[IteratorStateMachine(typeof(_003CExecute_003Ed__11))]
		public override IEnumerator Execute(DialogueBox dialogueBox)
		{
			return null;
		}
	}
}
