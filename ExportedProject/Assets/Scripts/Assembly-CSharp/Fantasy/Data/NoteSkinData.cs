using UnityEngine;

namespace Fantasy.Data
{
	[CreateAssetMenu(fileName = "NoteSkin", menuName = "Fantasy/Note Skin", order = -1)]
	public class NoteSkinData : ScriptableObject
	{
		public string Name;

		public string DisplayName;

		public float LaneWidth;

		public NoteSkinLane[] Lanes;
	}
}
