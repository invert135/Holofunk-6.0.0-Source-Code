using System;
using UnityEngine;

namespace Fantasy.Data
{
	[Serializable]
	public class CharacterIconSet
	{
		public Sprite losing;

		public Sprite neutral;

		public Sprite winning;

		public bool IsValid()
		{
			return false;
		}
	}
}
