using UnityEngine;

namespace Fantasy
{
	public abstract class SingletonMonoBehaviour<T> : MonoBehaviour where T : MonoBehaviour
	{
		private static T _instance;

		public static T Instance => null;
	}
}
