using System.Collections;

namespace Fantasy.API
{
	public interface ISongScript
	{
		string SongName { get; }

		IEnumerator Execute();
	}
}
