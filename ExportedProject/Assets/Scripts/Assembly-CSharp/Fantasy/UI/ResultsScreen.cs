using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using DG.Tweening;
using Fantasy.Scripts;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Fantasy.UI
{
	public class ResultsScreen : InputHandler
	{
		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass28_0
		{
			public ResultsScreen _003C_003E4__this;

			public bool complete;

			internal float _003CScript_003Eb__0()
			{
				return 0f;
			}

			internal void _003CScript_003Eb__1(float x)
			{
			}

			internal void _003CScript_003Eb__2()
			{
			}

			internal void _003CScript_003Eb__3()
			{
			}

			internal void _003CScript_003Eb__4()
			{
			}

			internal float _003CScript_003Eb__5()
			{
				return 0f;
			}

			internal void _003CScript_003Eb__6(float x)
			{
			}

			internal void _003CScript_003Eb__7()
			{
			}

			internal void _003CScript_003Eb__8()
			{
			}

			internal void _003CScript_003Eb__9()
			{
			}

			internal float _003CScript_003Eb__10()
			{
				return 0f;
			}

			internal void _003CScript_003Eb__11(float x)
			{
			}

			internal void _003CScript_003Eb__12()
			{
			}

			internal void _003CScript_003Eb__13()
			{
			}

			internal void _003CScript_003Eb__14()
			{
			}

			internal float _003CScript_003Eb__15()
			{
				return 0f;
			}

			internal void _003CScript_003Eb__16(float x)
			{
			}

			internal void _003CScript_003Eb__17()
			{
			}

			internal void _003CScript_003Eb__18()
			{
			}

			internal void _003CScript_003Eb__19()
			{
			}

			internal float _003CScript_003Eb__20()
			{
				return 0f;
			}

			internal void _003CScript_003Eb__21(float x)
			{
			}

			internal void _003CScript_003Eb__22()
			{
			}

			internal void _003CScript_003Eb__23()
			{
			}

			internal void _003CScript_003Eb__24()
			{
			}

			internal float _003CScript_003Eb__25()
			{
				return 0f;
			}

			internal void _003CScript_003Eb__26(float x)
			{
			}

			internal void _003CScript_003Eb__27()
			{
			}

			internal void _003CScript_003Eb__28()
			{
			}

			internal void _003CScript_003Eb__29()
			{
			}

			internal float _003CScript_003Eb__30()
			{
				return 0f;
			}

			internal void _003CScript_003Eb__31(float x)
			{
			}

			internal void _003CScript_003Eb__32()
			{
			}

			internal void _003CScript_003Eb__33()
			{
			}

			internal void _003CScript_003Eb__34()
			{
			}

			internal float _003CScript_003Eb__35()
			{
				return 0f;
			}

			internal void _003CScript_003Eb__36(float x)
			{
			}

			internal void _003CScript_003Eb__37()
			{
			}

			internal void _003CScript_003Eb__38()
			{
			}

			internal void _003CScript_003Eb__39()
			{
			}

			internal void _003CScript_003Eb__40()
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003CScript_003Ed__28 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public ResultsScreen _003C_003E4__this;

			private _003C_003Ec__DisplayClass28_0 _003C_003E8__1;

			private Sequence _003Cseq_003E5__2;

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
			public _003CScript_003Ed__28(int _003C_003E1__state)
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

		[Header("Resources")]
		public AudioClip InputSound;

		public AudioSource AloeMusic;

		public AudioSource FubukiMusic;

		[Header("References")]
		public RawImage Background;

		public TextMeshProUGUI SongTitle;

		[Header("Scoring")]
		public TextMeshProUGUI Score;

		public TextMeshProUGUI Accuracy;

		public Image Rank;

		public Sprite[] RankSprites;

		[Header("Stats")]
		public TextMeshProUGUI PerfectCount;

		public TextMeshProUGUI GreatCount;

		public TextMeshProUGUI GoodCount;

		public TextMeshProUGUI BadCount;

		public TextMeshProUGUI MissCount;

		public TextMeshProUGUI Combo;

		[Header("Parameters")]
		public float IncrementTime;

		public float IncrementDelay;

		public bool DisableMusic;

		public bool HasStarted;

		private Animator animator;

		private int oldScore;

		private float accumulator;

		private bool canContinue;

		private void Awake()
		{
		}

		private void Start()
		{
		}

		public void Show()
		{
		}

		public void PlayMusic()
		{
		}

		public void StartTally()
		{
		}

		[IteratorStateMachine(typeof(_003CScript_003Ed__28))]
		private IEnumerator Script()
		{
			return null;
		}
	}
}
