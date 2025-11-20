using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Fantasy.UI
{
	public class TitleCard : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CCardCoroutine_003Ed__11 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public TitleCard _003C_003E4__this;

			public float seconds;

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
			public _003CCardCoroutine_003Ed__11(int _003C_003E1__state)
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

		private Coroutine currentRoutine;

		[Header("Status")]
		public string Title;

		public string Artist;

		public Color Color;

		[Header("References")]
		[SerializeField]
		private TextMeshProUGUI TitleRef;

		[SerializeField]
		private TextMeshProUGUI ArtistRef;

		[SerializeField]
		private Image ImageRef;

		[SerializeField]
		private Animator animator;

		private void Start()
		{
		}

		private void Update()
		{
		}

		public void Show(float seconds = 5f)
		{
		}

		[IteratorStateMachine(typeof(_003CCardCoroutine_003Ed__11))]
		private IEnumerator CardCoroutine(float seconds)
		{
			return null;
		}
	}
}
