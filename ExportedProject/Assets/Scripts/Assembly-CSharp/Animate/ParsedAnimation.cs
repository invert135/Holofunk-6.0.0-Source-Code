using System;

namespace Animate
{
	[Serializable]
	public class ParsedAnimation
	{
		public AnimationFile ANIMATION;

		public SymbolDict SYMBOL_DICTIONARY;

		public meta metadata;
	}
}
