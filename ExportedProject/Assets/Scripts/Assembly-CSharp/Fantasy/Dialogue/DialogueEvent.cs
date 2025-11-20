using System;
using System.Collections;
using UnityEngine;

namespace Fantasy.Dialogue
{
	[Serializable]
	public abstract class DialogueEvent : ScriptableObject
	{
		public abstract bool Advance { get; set; }

		public abstract IEnumerator Execute(DialogueBox dialogueBox);
	}
}
