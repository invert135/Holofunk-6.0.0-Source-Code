using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Fantasy.Data;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Fantasy.Menus
{
	public class CharacterSelect : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerClickHandler
	{
		[CompilerGenerated]
		private sealed class _003CSetToggleState_003Ed__16 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public CharacterSelect _003C_003E4__this;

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
			public _003CSetToggleState_003Ed__16(int _003C_003E1__state)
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
		public GameObject Option;

		public AudioClip SelectSound;

		public AudioClip SelectionChanged;

		[Header("References")]
		public Image Icon;

		public TextMeshProUGUI Label;

		public RectTransform Contents;

		public Image OpponentIndicator;

		public Animator OpponentToggle;

		public Sprite LockedIcon;

		private CharacterDatabase[] characters;

		private bool active;

		private Animator animator;

		private float boxNormalTime;

		private void Start()
		{
		}

		private void UpdateBoxTime()
		{
		}

		public void OnPointerClick(PointerEventData eventData)
		{
		}

		[IteratorStateMachine(typeof(_003CSetToggleState_003Ed__16))]
		private IEnumerator SetToggleState()
		{
			return null;
		}

		public void OnPointerEnter(PointerEventData eventData)
		{
		}

		public void OnPointerExit(PointerEventData eventData)
		{
		}

		public void SetCharacter(int index)
		{
		}

		public void SetToggleHover(bool hover)
		{
		}

		public void ToggleOpponentMode()
		{
		}
	}
}
