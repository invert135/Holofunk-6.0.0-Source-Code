using System;

namespace Animate
{
	[Serializable]
	public class Layer
	{
		public string Layer_name;

		public string Layer_type;

		public string Clipped_by;

		public Frame[] Frames;

		public int LayerDuration;
	}
}
