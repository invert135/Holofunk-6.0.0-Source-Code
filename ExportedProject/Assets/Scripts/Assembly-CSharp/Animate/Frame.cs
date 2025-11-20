using System;

namespace Animate
{
	[Serializable]
	public class Frame
	{
		public string name;

		public int index;

		public int duration;

		public float zDepth;

		public Element[] elements;
	}
}
