using System;
using UnityEngine;

namespace Fantasy.Data
{
	[Serializable]
	public class DialogueData
	{
		public string atlas;

		public BasicAnimation[] frames;

		public Vector2 position;

		public float scale;

		public string shortName;

		public string longName;

		public DialogueSounds dialogueSettings;
	}
}
