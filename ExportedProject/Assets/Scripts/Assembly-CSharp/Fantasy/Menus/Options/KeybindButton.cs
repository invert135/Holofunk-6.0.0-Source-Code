using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Fantasy.Menus.Options
{
	public class KeybindButton : MonoBehaviour
	{
		public enum KeybindType
		{
			Keyboard = 0,
			Gamepad = 1
		}

		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass9_0
		{
			public string[] directions;

			internal bool _003CSetKeybindCoroutine_003Eb__4(InputControl x)
			{
				return false;
			}
		}

		[CompilerGenerated]
		private sealed class _003CSetKeybindCoroutine_003Ed__9 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public KeybindButton _003C_003E4__this;

			private _003C_003Ec__DisplayClass9_0 _003C_003E8__1;

			private OptionsMenu _003Coptions_003E5__2;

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
			public _003CSetKeybindCoroutine_003Ed__9(int _003C_003E1__state)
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

		[Header("Save Data")]
		public string Target;

		public KeybindType Type;

		public int BindIndex;

		[Header("References")]
		public TextMeshProUGUI ButtonText;

		private void Start()
		{
		}

		public void StartSetKeybind()
		{
		}

		public void StopSetKeybind()
		{
		}

		public void UpdateDisplay()
		{
		}

		[IteratorStateMachine(typeof(_003CSetKeybindCoroutine_003Ed__9))]
		private IEnumerator SetKeybindCoroutine()
		{
			return null;
		}
	}
}
