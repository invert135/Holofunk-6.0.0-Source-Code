using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Fantasy.API;
using Fantasy.Data;
using Fantasy.Game;
using Fantasy.Objects;
using Fantasy.UI;
using UnityEngine;

namespace HoloFunk
{
	[ChartTypeBind(CharacterChartType.Player)]
	[NoteTypeBind("doogchainsaw")]
	public class DoogChainsawNoteHandler : SongEventHandler
	{
		[CompilerGenerated]
		private sealed class _003CDodgeScript_003Ed__25 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public Character character;

			public float time;

			public DoogChainsawNoteHandler _003C_003E4__this;

			private WaitForSecond _003Cs_003E5__2;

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
			public _003CDodgeScript_003Ed__25(int _003C_003E1__state)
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

		[CompilerGenerated]
		private sealed class _003CDamageScript_003Ed__26 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public Character character;

			public float time;

			public DoogChainsawNoteHandler _003C_003E4__this;

			private GameObject _003CgObj_003E5__2;

			private HealthBar _003ChealthBar_003E5__3;

			private Vector2 _003ChealthBarBasePos_003E5__4;

			private float _003Cangle_003E5__5;

			private float _003ChealthAngle_003E5__6;

			private int _003Ci_003E5__7;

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
			public _003CDamageScript_003Ed__26(int _003C_003E1__state)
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

		[CompilerGenerated]
		private sealed class _003CKoroneAnimScript_003Ed__27 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public DoogChainsawNoteHandler _003C_003E4__this;

			public Character character;

			private int _003Ci_003E5__2;

			private WaitForSecond _003Cs_003E5__3;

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
			public _003CKoroneAnimScript_003Ed__27(int _003C_003E1__state)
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

		[Header("Assets")]
		public Sprite[] Sprites;

		public Sprite[] PulseSprites;

		public AudioClip AttackSound;

		[Range(0f, 1f)]
		public float AttackSoundVolume;

		public AudioClip DodgeSound;

		[Range(0f, 1f)]
		public float DodgeSoundVolume;

		public AudioClip DamageSound;

		[Range(0f, 1f)]
		public float DamageSoundVolume;

		public float Damage;

		public int DamageShakeAmount;

		public float DamageShakeDistance;

		public float HealthShakeDistance;

		public string KoroneAnimation;

		public float AnimationDelay;

		public float AttackSoundDelay;

		public float KoroneAnimLockout;

		public float AloeAnimationDelay;

		public float AloeDodgeLockout;

		public float AloeDamageLockout;

		private float[] attackTimes;

		protected override void Start()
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

		public override NoteEventResult OnNoteMiss(NoteData note)
		{
			return default(NoteEventResult);
		}

		[IteratorStateMachine(typeof(_003CDodgeScript_003Ed__25))]
		private IEnumerator DodgeScript(Character character, float time)
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CDamageScript_003Ed__26))]
		private IEnumerator DamageScript(Character character, float time)
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CKoroneAnimScript_003Ed__27))]
		private IEnumerator KoroneAnimScript(Character character)
		{
			return null;
		}
	}
}
