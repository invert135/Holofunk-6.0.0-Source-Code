using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Fantasy.Scripts
{
	public class TitleScript : InputHandler
	{
		[CompilerGenerated]
		private sealed class _003CTitleSequence_003Ed__14 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public TitleScript _003C_003E4__this;

			private float _003CBeatInSeconds_003E5__2;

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
			public _003CTitleSequence_003Ed__14(int _003C_003E1__state)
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

		public AudioSource Music;

		public float BPM;

		public float TimeOffset;

		[Header("Title Options")]
		public string NextScene;

		public bool DevFumos;

		public Sprite[] fumoSprites;

		private bool SkippedIntro;

		private string[] WackyText;

		private IEnumerator TitleSeq;

		private int AlphabetRow;

		private List<GameObject> ManagedAlphabets;

		private List<GameObject> ManagedFumos;

		private void Start()
		{
		}

		private void onEnter(InputAction.CallbackContext obj)
		{
		}

		private void GoToTitle()
		{
		}

		private void FlashScreen(float duration)
		{
		}

		private void FixedUpdate()
		{
		}

		[IteratorStateMachine(typeof(_003CTitleSequence_003Ed__14))]
		private IEnumerator TitleSequence()
		{
			return null;
		}

		private void CreateText(string str, Vector3? position = null)
		{
		}

		private void DeleteAllText()
		{
		}

		private void SpawnFumos()
		{
		}

		private void CreateFlyingFumo(int index)
		{
		}
	}
}
