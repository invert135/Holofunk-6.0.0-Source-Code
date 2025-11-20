using UnityEngine;

namespace Fantasy.Data
{
	[CreateAssetMenu(fileName = "IconSet", menuName = "Fantasy/Character Icon Set", order = 0)]
	public class IconSetObject : ScriptableObject
	{
		public Sprite losing;

		public Sprite neutral;

		public Sprite winning;

		public static implicit operator CharacterIconSet(IconSetObject s)
		{
			return null;
		}
	}
}
