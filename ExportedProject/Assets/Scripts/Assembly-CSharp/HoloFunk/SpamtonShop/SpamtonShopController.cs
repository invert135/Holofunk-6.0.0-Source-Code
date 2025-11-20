using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Fantasy;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace HoloFunk.SpamtonShop
{
	public class SpamtonShopController : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CGlitchRoutine_003Ed__29 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public SpamtonShopController _003C_003E4__this;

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
			public _003CGlitchRoutine_003Ed__29(int _003C_003E1__state)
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

		public IShopState ShopState;

		[Header("Resources")]
		public GameObject TextBox;

		public GameObject BasicText;

		public Sprite Soul;

		public Texture2D Background;

		public AudioSource PurchaseSound;

		[Header("References")]
		public AudioSource Music;

		public Animator Phone;

		public GameObject BottomPanel;

		public GameObject GlitchEffects;

		public GameObject SineGlitches;

		[Header("Data")]
		public int Kromer;

		public FloatDictionary KromerExceptions;

		public int[] PhoneRingTimes;

		public ShopItem[] Items;

		public ShopItem[] FubukiItems;

		public ShopItem[] SecondPageItems;

		public ShopItem[] SecondPageHolomemItems;

		public TalkText[] TalkItems;

		public string[] LeaveText;

		private int lastMusicTime;

		private float[] sineRandL;

		private float[] sineRandW;

		private float[] sineRandX;

		private int glitchTimer;

		private int glitchTimer2;

		private int sineTimer;

		private void Start()
		{
		}

		private void Update()
		{
		}

		[IteratorStateMachine(typeof(_003CGlitchRoutine_003Ed__29))]
		private IEnumerator GlitchRoutine()
		{
			return null;
		}

		public void ChangeState(IShopState state)
		{
		}

		public DeltaruneTextBox CreateTextBox(Vector2 position, Vector2 size, string text)
		{
			return null;
		}

		public TextMeshProUGUI CreateText(Vector2 position, string text)
		{
			return null;
		}

		public Image CreateSoul(Vector2 position)
		{
			return null;
		}
	}
}
