using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine.UI;

namespace HoloFunk.SpamtonShop
{
	public class StateMain : IShopState
	{
		[CompilerGenerated]
		private sealed class _003CHelpCoroutine_003Ed__13 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public SpamtonShopController shop;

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
			public _003CHelpCoroutine_003Ed__13(int _003C_003E1__state)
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

		private static readonly string[] MenuIems;

		public DeltaruneTextBox LeftBox;

		public DeltaruneTextBox RightBox;

		public DeltaruneTextBox WholeBox;

		public List<TextMeshProUGUI> OtherText;

		public Image Soul;

		private int selection;

		private bool shopStart;

		public StateMain(bool startMessage = false)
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

		public void UpdateSoul()
		{
		}

		[IteratorStateMachine(typeof(_003CHelpCoroutine_003Ed__13))]
		private IEnumerator HelpCoroutine(SpamtonShopController shop)
		{
			return null;
		}
	}
}
