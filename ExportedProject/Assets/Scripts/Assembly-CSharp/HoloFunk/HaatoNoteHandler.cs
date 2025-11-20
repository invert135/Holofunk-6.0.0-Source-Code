using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Fantasy.API;
using Fantasy.Data;
using Fantasy.Game;
using Fantasy.Objects;
using Fantasy.Scripts;
using UnityEngine;
using UnityEngine.UI;

namespace HoloFunk
{
	[ChartTypeBind(CharacterChartType.Opponent)]
	[ChartTypeBind(CharacterChartType.Player)]
	[MineHandler(true)]
	[NoteTypeBind("haato")]
	public class HaatoNoteHandler : SongEventHandler
	{
		[CompilerGenerated]
		private sealed class _003CEffectScript_003Ed__17 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			private int _003Cshakes_003E5__2;

			private float _003CshakeTime_003E5__3;

			private float _003CuiDistance_003E5__4;

			private CameraScript _003Ccamera_003E5__5;

			private RectTransform _003Cui_003E5__6;

			private float _003Cangle_003E5__7;

			private int _003Ci_003E5__8;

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
			public _003CEffectScript_003Ed__17(int _003C_003E1__state)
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
		public Sprite[] noteSprites;

		public Sprite[] tailSprites;

		public Sprite[] endSprites;

		public GameObject[] noteSplashes;

		public AudioClip hitSound;

		[Header("Damage")]
		public float HitDamage;

		public float HitHealthReduction;

		public float HoldDamage;

		public float HoldHealthReduction;

		private Image overlay;

		private Coroutine effectCoroutine;

		private new void Start()
		{
		}

		public override void BeforeNoteCreate(NoteData note)
		{
		}

		public override void OnNoteCreate(Note note)
		{
		}

		public override NoteEventResult OnNoteHit(NoteData note, NoteHitType hit)
		{
			return default(NoteEventResult);
		}

		public override NoteEventResult OnNoteHeld(NoteData note)
		{
			return default(NoteEventResult);
		}

		public override NoteEventResult OnNoteMiss(NoteData note)
		{
			return default(NoteEventResult);
		}

		[IteratorStateMachine(typeof(_003CEffectScript_003Ed__17))]
		private IEnumerator EffectScript()
		{
			return null;
		}
	}
}
