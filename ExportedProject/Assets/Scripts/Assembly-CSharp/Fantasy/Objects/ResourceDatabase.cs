using UnityEngine;

namespace Fantasy.Objects
{
	[CreateAssetMenu(fileName = "Resources", menuName = "Fantasy/Resource Database", order = -1)]
	public class ResourceDatabase : ScriptableObject
	{
		public ObjectDictionary Resources;

		public Object this[string key] => null;
	}
}
