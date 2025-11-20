using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace Fantasy.UI
{
	public class Countdown : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CStartCountdown_003Ed__12 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public Countdown _003C_003E4__this;

			private float _003CwaitTime_003E5__2;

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
			public _003CStartCountdown_003Ed__12(int _003C_003E1__state)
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

		[Header("Sprites")]
		public Sprite ThreeSprite;

		public Sprite TwoSprite;

		public Sprite OneSprite;

		public Sprite GoSprite;

		[Header("Audio Clips")]
		public AudioClip Three;

		public AudioClip Two;

		public AudioClip One;

		public AudioClip Go;

		[Header("Other")]
		public bool Fade;

		public Action<int, Sprite, AudioClip> OnSecondHit;

		private void Awake()
		{
		}

		public void Begin()
		{
		}

		[IteratorStateMachine(typeof(_003CStartCountdown_003Ed__12))]
		private IEnumerator StartCountdown()
		{
			return null;
		}

		public void OnSecond(int i, Sprite sprite, AudioClip audioClip)
		{
		}

		public Image CreateSprite(Sprite sprite)
		{
			return null;
		}
	}
}
