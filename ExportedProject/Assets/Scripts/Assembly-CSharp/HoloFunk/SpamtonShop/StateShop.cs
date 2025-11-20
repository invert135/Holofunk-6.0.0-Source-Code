using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace HoloFunk.SpamtonShop
{
	internal class StateShop : IShopState
	{
		[CompilerGenerated]
		private sealed class _003CShopPriceRoutine_003Ed__22 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public StateShop _003C_003E4__this;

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
			public _003CShopPriceRoutine_003Ed__22(int _003C_003E1__state)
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

		public ShopItem[] items;

		public DeltaruneTextBox PopUpBox;

		public DeltaruneTextBox LeftBox;

		public DeltaruneTextBox RightBox;

		public List<TextMeshProUGUI> OtherText;

		public List<TextMeshProUGUI> ItemList;

		public List<TextMeshProUGUI> PriceList;

		public Image Soul;

		private Coroutine shopPriceRoutine;

		private bool purchaseMode;

		private int lastSelection;

		private int selection;

		private int purchaseSelection;

		private int priceLoops;

		public StateShop(ShopItem[] items)
		{
		}

		public void OnStart(SpamtonShopController shop)
		{
		}

		public void OnEnd(SpamtonShopController shop)
		{
		}

		public void OnUpdate(SpamtonShopController shop)
		{
		}

		public void UpdateShopMode(SpamtonShopController shop)
		{
		}

		public void UpdatePurchaseMode(SpamtonShopController shop)
		{
		}

		public void UpdateScene(SpamtonShopController shop)
		{
		}

		public void ChangeMode(SpamtonShopController shop, bool purchasing)
		{
		}

		[IteratorStateMachine(typeof(_003CShopPriceRoutine_003Ed__22))]
		private IEnumerator ShopPriceRoutine(SpamtonShopController shop)
		{
			return null;
		}
	}
}
