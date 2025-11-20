using System.Collections;

namespace Fantasy.API
{
	public interface IModifier
	{
		bool Enabled { get; }

		IEnumerator Execute();
	}
}
