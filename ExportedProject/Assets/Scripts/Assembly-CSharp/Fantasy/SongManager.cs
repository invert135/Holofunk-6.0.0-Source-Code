using UnityEngine;

namespace Fantasy
{
	[CreateAssetMenu(fileName = "SongManager", menuName = "Fantasy/Song Management Asset", order = 1000)]
	public class SongManager : ScriptableObject
	{
		public string[] Songs;
	}
}
