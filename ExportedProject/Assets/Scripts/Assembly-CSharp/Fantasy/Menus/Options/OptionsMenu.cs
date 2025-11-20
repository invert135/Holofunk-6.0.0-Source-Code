using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

namespace Fantasy.Menus.Options
{
	public class OptionsMenu : MenuSelector
	{
		[CompilerGenerated]
		private sealed class _003Cdummy_003Ed__8 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public OptionsMenu _003C_003E4__this;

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
			public _003Cdummy_003Ed__8(int _003C_003E1__state)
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

		[Header("Options Menu")]
		public TextMeshProUGUI Title;

		public TextMeshProUGUI Description;

		public int OptionIndex;

		public bool SelOptions;

		public Action EndCallback;

		private bool oldDownscroll;

		protected override void Start()
		{
		}

		public void Show()
		{
		}

		[IteratorStateMachine(typeof(_003Cdummy_003Ed__8))]
		private IEnumerator dummy()
		{
			return null;
		}

		public void Hide()
		{
		}

		public void Left()
		{
		}

		public void Right()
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

		public void Back()
		{
		}

		public void Deselect()
		{
		}

		public override void UpdateSelection()
		{
		}
	}
}
