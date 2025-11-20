using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Fantasy.API;
using Fantasy.Data;
using Fantasy.Game;
using Fantasy.Objects;
using UnityEngine;

namespace HoloFunk
{
	[NoteTypeBind("paint")]
	[ChartTypeBind(CharacterChartType.Opponent)]
	public class PaintNoteHandler : SongEventHandler
	{
		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass7_0
		{
			public PaintNoteHandler _003C_003E4__this;

			public int lane;

			internal bool _003CPlayOpponentNoteHit_003Eb__0()
			{
				return false;
			}

			internal bool _003CPlayOpponentNoteHit_003Eb__1()
			{
				return false;
			}
		}

		[CompilerGenerated]
		private sealed class _003CPlayOpponentNoteHit_003Ed__7 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public PaintNoteHandler _003C_003E4__this;

			public int lane;

			private _003C_003Ec__DisplayClass7_0 _003C_003E8__1;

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
			public _003CPlayOpponentNoteHit_003Ed__7(int _003C_003E1__state)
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

		public GameObject[] splatterPrefabs;

		private Canvas gameOverlays;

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

		[IteratorStateMachine(typeof(_003CPlayOpponentNoteHit_003Ed__7))]
		private IEnumerator PlayOpponentNoteHit(int lane)
		{
			return null;
		}

		private void PlayAnim(string name)
		{
		}

		private void SplatterScreen(int lane)
		{
		}
	}
}
