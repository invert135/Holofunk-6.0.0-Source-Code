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
	[NoteTypeBind("rushia")]
	[ChartTypeBind(CharacterChartType.Opponent)]
	[ChartTypeBind(CharacterChartType.Player)]
	public class RushiaNoteHandler : SongEventHandler
	{
		[CompilerGenerated]
		private sealed class _003CEffectScript_003Ed__13 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public RushiaNoteHandler _003C_003E4__this;

			private int _003Cshakes_003E5__2;

			private float _003CshakeTime_003E5__3;

			private float _003CeffLength_003E5__4;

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
			public _003CEffectScript_003Ed__13(int _003C_003E1__state)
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
		public AudioClip[] deathQuotes;

		public Sprite[] noteSprites;

		public Texture2D[] tailSprites;

		public Sprite[] endSprites;

		[Header("Damage")]
		public float HitDamage;

		public float HoldDamage;

		private Image overlay;

		private Coroutine effectCoroutine;

		private void Awake()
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

		[IteratorStateMachine(typeof(_003CEffectScript_003Ed__13))]
		private IEnumerator EffectScript(float shakeDistance)
		{
			return null;
		}
	}
}
