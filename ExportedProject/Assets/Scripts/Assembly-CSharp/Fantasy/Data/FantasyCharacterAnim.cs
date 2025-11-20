using System;
using UnityEngine;

namespace Fantasy.Data
{
	[Serializable]
	public class FantasyCharacterAnim
	{
		public string name;

		[HideInInspector]
		public string atlas;

		[HideInInspector]
		public string prefix;

		[HideInInspector]
		public int[] indices;

		[HideInInspector]
		public float frameRate;

		[HideInInspector]
		public Vector2 offsets;

		[HideInInspector]
		public int holdStart;

		[HideInInspector]
		public int holdEnd;

		[HideInInspector]
		public bool loop;

		[HideInInspector]
		public bool useBPMSpeed;

		public bool idleInterrupt;

		public bool noteInterrupt;

		public bool losing;

		public bool winning;

		public bool miss;

		public string overrideAnim;

		public string flipXOverride;

		public string next;
	}
}
