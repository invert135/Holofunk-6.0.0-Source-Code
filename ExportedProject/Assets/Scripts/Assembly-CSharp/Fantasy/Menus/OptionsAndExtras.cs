using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using DG.Tweening;
using Fantasy.Objects;
using HoloFunk.SpamtonShop;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Fantasy.Menus
{
	public class OptionsAndExtras : MenuSelector
	{
		[Serializable]
		public class FumoInfo
		{
			public string Name;

			public GameObject Prefab;

			public bool Explosion;

			public bool ExplosionSound;

			public int Weight;

			public string[] Sequence;

			public KeyCode Key;

			public KeyCode Modifier;
		}

		[Serializable]
		public struct FumoDesc
		{
			public Fumo Fumo;

			public int Info;
		}

		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass31_0
		{
			public DeltaruneTextBox textBox;

			internal bool _003CLockedSpamtonDoor_003Eb__0()
			{
				return false;
			}
		}

		[CompilerGenerated]
		private sealed class _003CLockedSpamtonDoor_003Ed__31 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public OptionsAndExtras _003C_003E4__this;

			private _003C_003Ec__DisplayClass31_0 _003C_003E8__1;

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
			public _003CLockedSpamtonDoor_003Ed__31(int _003C_003E1__state)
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
		private sealed class _003CSpamtonTransition_003Ed__34 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public OptionsAndExtras _003C_003E4__this;

			private int _003Ci_003E5__2;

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
			public _003CSpamtonTransition_003Ed__34(int _003C_003E1__state)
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

		[Header("References")]
		public GameObject TextBox;

		public GameObject SpamtonTransitionSquare;

		public GameObject MenuOptions;

		public GameObject[] OptionPointers;

		[Header("Fumos")]
		public GameObject Explosion;

		public AudioClip ExplosionSound;

		public AudioClip SpawnSound;

		public FumoInfo[] Fumos;

		public List<FumoDesc> ActiveFumos;

		private bool inFumoMode;

		private int lastFumo;

		private int fumoSequenceIndex;

		private string[] fumoSequence;

		private AudioSource[] MenuMusic;

		protected override void Start()
		{
		}

		protected override void Awake()
		{
		}

		private void SpawnFumo(string name)
		{
		}

		private void SpawnFumo(InputAction.CallbackContext obj)
		{
		}

		private void SpawnFumo(int index)
		{
		}

		private void SpawnRandomFumo()
		{
		}

		private void ExplodeAllFumos()
		{
		}

		private void Update()
		{
		}

		public void Up()
		{
		}

		public void Down()
		{
		}

		public void Select()
		{
		}

		public void Appear(bool visible = true, float time = 1f, Ease ease = Ease.Linear, Action endCallback = null)
		{
		}

		public void Back()
		{
		}

		public override void UpdateSelection()
		{
		}

		public void StartLockedSpamtonDoor()
		{
		}

		[IteratorStateMachine(typeof(_003CLockedSpamtonDoor_003Ed__31))]
		private IEnumerator LockedSpamtonDoor()
		{
			return null;
		}

		public DeltaruneTextBox CreateTextBox(Vector2 position, Vector2 size, string text)
		{
			return null;
		}

		public void StartSpamtonTransition()
		{
		}

		[IteratorStateMachine(typeof(_003CSpamtonTransition_003Ed__34))]
		private IEnumerator SpamtonTransition()
		{
			return null;
		}
	}
}
