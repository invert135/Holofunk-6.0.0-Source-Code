using System;

namespace Animate
{
	[Serializable]
	public class AnimationFile
	{
		public string name;

		public StageProperties StageInstance;

		public string SYMBOL_name;

		public TimeLine TIMELINE;
	}
}
