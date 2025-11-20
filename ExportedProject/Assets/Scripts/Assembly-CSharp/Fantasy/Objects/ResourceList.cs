using UnityEngine;

namespace Fantasy.Objects
{
	[CreateAssetMenu(fileName = "Resources", menuName = "Fantasy/Resource List", order = -1)]
	public class ResourceList : ScriptableObject
	{
		public Object[] Resources;

		public Object this[int i] => null;
	}
}
