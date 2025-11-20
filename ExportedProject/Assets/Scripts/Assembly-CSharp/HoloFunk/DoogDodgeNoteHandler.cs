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
using Fantasy.UI;
using UnityEngine;

namespace HoloFunk
{
	[NoteTypeBind("doogdodge")]
	[ChartTypeBind(CharacterChartType.Player)]
	public class DoogDodgeNoteHandler : SongEventHandler
	{
		[CompilerGenerated]
		private sealed class _003CDodgeScript_003Ed__23 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public float time;

			public Character character;

			public DoogDodgeNoteHandler _003C_003E4__this;

			private CameraScript _003Ccam_003E5__2;

			private float _003ColdZ_003E5__3;

			private float _003ColdSpeed_003E5__4;

			private float _003ColdLerp_003E5__5;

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
			public _003CDodgeScript_003Ed__23(int _003C_003E1__state)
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
		private sealed class _003CDamageScript_003Ed__24 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public float time;

			public DoogDodgeNoteHandler _003C_003E4__this;

			public Character character;

			private GameObject _003CgObj_003E5__2;

			private CameraScript _003Ccam_003E5__3;

			private float _003ColdZ_003E5__4;

			private float _003ColdSpeed_003E5__5;

			private float _003ColdLerp_003E5__6;

			private SpriteRenderer _003Cbg_003E5__7;

			private StageController _003Cstage_003E5__8;

			private HealthBar _003ChealthBar_003E5__9;

			private Vector2 _003ChealthBarBasePos_003E5__10;

			private float _003Cangle_003E5__11;

			private float _003ChealthAngle_003E5__12;

			private int _003Ci_003E5__13;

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
			public _003CDamageScript_003Ed__24(int _003C_003E1__state)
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

		public Sprite Sprite;

		public Sprite PulseSprite;

		[Header("Miss Event Data")]
		public Sprite DamageBG;

		public Sprite KillBG;

		public AudioClip DamageSound;

		public AudioClip KillSound;

		public AudioClip DodgeSound;

		public float BGTweenDelay;

		public float BGTweenTime;

		public float BGTweenOutTime;

		public float SlowdownScale;

		public float DamageSoundVolume;

		public float KillSoundVolume;

		public float DodgeSoundVolume;

		public float Damage;

		public int DamageShakeAmount;

		public float DamageShakeDistance;

		public float HealthShakeDistance;

		public float KnockbackDistance;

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

		[IteratorStateMachine(typeof(_003CDodgeScript_003Ed__23))]
		private IEnumerator DodgeScript(Character character, float time)
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CDamageScript_003Ed__24))]
		private IEnumerator DamageScript(Character character, float time)
		{
			return null;
		}
	}
}
