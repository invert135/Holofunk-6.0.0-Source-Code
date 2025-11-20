using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Fantasy.Dialogue
{
	public class DialogueBox : MonoBehaviour
	{
		[Serializable]
		public class DialogueBoxSet
		{
			public GameObject SetHolder;

			public TextMeshProUGUI NameBox;

			public TextMeshProUGUI TextBox;

			public Image AdvanceIndicator;

			public AudioSource AdvanceSound;
		}

		[CompilerGenerated]
		private sealed class _003CDialogueScript_003Ed__24 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public DialogueBox _003C_003E4__this;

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
			public _003CDialogueScript_003Ed__24(int _003C_003E1__state)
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
		public DialogueScript Script;

		[Header("References")]
		public AudioSource BGM;

		public Image Background;

		public Animator DialogueBoxAnimator;

		public RectTransform PortraitHolder;

		public RectTransform OverlayHolder;

		public DialogueBoxSet[] BoxSets;

		[Header("Data")]
		public Action OnCompleteCallback;

		public bool IsCompleted;

		private int currentBoxSet;

		private DialogueEvent currentEvent;

		public TextMeshProUGUI NameBox => null;

		public TextMeshProUGUI TextBox => null;

		public Image AdvanceIndicator => null;

		public AudioSource AdvanceSound => null;

		public void Begin(DialogueScript script)
		{
		}

		[ContextMenu("Begin Script")]
		public void Begin()
		{
		}

		public void SetBoxSet(int index)
		{
		}

		private void Update()
		{
		}

		[IteratorStateMachine(typeof(_003CDialogueScript_003Ed__24))]
		private IEnumerator DialogueScript()
		{
			return null;
		}
	}
}
