using System;
using UnityEngine;

namespace Fantasy.Dialogue
{
	[CreateAssetMenu(fileName = "Dialogue", menuName = "Fantasy/Dialogue Script", order = -1)]
	public class DialogueScript : ScriptableObject
	{
		public GameObject DialogueBox;

		public DialogueEvent[] Events;

		[NonSerialized]
		public int eventIndex;

		public DialogueEvent Next()
		{
			return null;
		}
	}
}
